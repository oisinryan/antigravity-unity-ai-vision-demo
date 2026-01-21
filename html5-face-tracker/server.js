/**
 * WebSocket Bridge Server
 * Relays face tracking data from HTML5 page to Unity
 * 
 * Usage:
 *   node server.js
 * 
 * The server:
 * - Serves the HTML5 face tracker page on http://localhost:3000
 * - Runs a WebSocket server on ws://localhost:8081
 * - Relays messages from browser clients to Unity clients
 */

const http = require('http');
const fs = require('fs');
const path = require('path');
const { WebSocketServer, WebSocket } = require('ws');

const HTTP_PORT = 3000;
const WS_PORT = 8081;

// Track connected clients
const clients = {
    browsers: new Set(),  // HTML5 face tracker pages
    unity: new Set()      // Unity game instances
};

// ============================================
// HTTP Server (serves the HTML5 page)
// ============================================

const httpServer = http.createServer((req, res) => {
    let filePath = req.url === '/' ? '/index.html' : req.url;
    filePath = path.join(__dirname, filePath);
    
    const extname = path.extname(filePath);
    const contentTypes = {
        '.html': 'text/html',
        '.js': 'text/javascript',
        '.css': 'text/css',
        '.json': 'application/json',
        '.png': 'image/png',
        '.jpg': 'image/jpeg',
        '.ico': 'image/x-icon'
    };
    
    const contentType = contentTypes[extname] || 'application/octet-stream';
    
    fs.readFile(filePath, (err, content) => {
        if (err) {
            if (err.code === 'ENOENT') {
                res.writeHead(404);
                res.end('Not Found');
            } else {
                res.writeHead(500);
                res.end('Server Error');
            }
        } else {
            res.writeHead(200, { 'Content-Type': contentType });
            res.end(content);
        }
    });
});

httpServer.listen(HTTP_PORT, () => {
    console.log(`\n🌐 HTTP Server running at http://localhost:${HTTP_PORT}`);
    console.log(`   Open this URL in your browser to start face tracking\n`);
});

// ============================================
// WebSocket Server (bridges browser ↔ Unity)
// ============================================

const wss = new WebSocketServer({ port: WS_PORT });

wss.on('connection', (ws, req) => {
    const clientIP = req.socket.remoteAddress;
    const userAgent = req.headers['user-agent'] || '';
    
    // Determine client type based on user agent or first message
    let clientType = 'unknown';
    
    // Browser clients typically have full user agent strings
    if (userAgent.includes('Mozilla') || userAgent.includes('Chrome')) {
        clientType = 'browser';
        clients.browsers.add(ws);
        console.log(`🌐 Browser connected (${clients.browsers.size} browsers, ${clients.unity.size} Unity)`);
    } else {
        // Assume Unity client
        clientType = 'unity';
        clients.unity.add(ws);
        console.log(`🎮 Unity connected (${clients.browsers.size} browsers, ${clients.unity.size} Unity)`);
    }
    
    ws.clientType = clientType;
    
    ws.on('message', (data) => {
        const message = data.toString();
        
        // If this is from a browser, relay to all Unity clients
        if (ws.clientType === 'browser') {
            clients.unity.forEach(unityClient => {
                if (unityClient.readyState === WebSocket.OPEN) {
                    unityClient.send(message);
                }
            });
        }
        
        // If this is from Unity, relay to browsers (for bidirectional communication)
        if (ws.clientType === 'unity') {
            clients.browsers.forEach(browserClient => {
                if (browserClient.readyState === WebSocket.OPEN) {
                    browserClient.send(message);
                }
            });
        }
    });
    
    ws.on('close', () => {
        if (ws.clientType === 'browser') {
            clients.browsers.delete(ws);
            console.log(`🌐 Browser disconnected (${clients.browsers.size} browsers, ${clients.unity.size} Unity)`);
        } else {
            clients.unity.delete(ws);
            console.log(`🎮 Unity disconnected (${clients.browsers.size} browsers, ${clients.unity.size} Unity)`);
        }
    });
    
    ws.on('error', (err) => {
        console.error(`WebSocket error: ${err.message}`);
    });
});

console.log(`\n🔌 WebSocket Server running at ws://localhost:${WS_PORT}`);
console.log(`   Unity connects here to receive face tracking data\n`);

// ============================================
// Status logging
// ============================================

setInterval(() => {
    const browserCount = clients.browsers.size;
    const unityCount = clients.unity.size;
    
    if (browserCount > 0 || unityCount > 0) {
        // Only log if there are active connections
        // console.log(`📊 Active: ${browserCount} browsers, ${unityCount} Unity clients`);
    }
}, 10000);

// Graceful shutdown
process.on('SIGINT', () => {
    console.log('\n\nShutting down servers...');
    
    wss.clients.forEach(client => {
        client.close();
    });
    
    wss.close();
    httpServer.close();
    
    console.log('Goodbye! 👋\n');
    process.exit(0);
});

console.log('============================================');
console.log('  Face Tracker → Unity Bridge');
console.log('============================================');
console.log('');
console.log('Quick Start:');
console.log('  1. Open http://localhost:3000 in your browser');
console.log('  2. Click "Start Tracking" to enable face detection');
console.log('  3. Click "Connect to Unity" to start sending data');
console.log('  4. Run Unity with Html5FacePipe component');
console.log('');
console.log('Press Ctrl+C to stop the server');
console.log('============================================\n');
