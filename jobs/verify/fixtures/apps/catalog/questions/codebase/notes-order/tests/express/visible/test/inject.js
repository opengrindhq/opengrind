const { Readable } = require('node:stream');

// Sends one request through the app in this process, with no port: the request is a stream, the response collects what is written.
function inject(app, method, url, body) {
  return new Promise((resolve, reject) => {
    const payload = body === undefined ? '' : JSON.stringify(body);
    const req = Readable.from(payload ? [Buffer.from(payload)] : []);
    Object.assign(req, { method, url, headers: { 'content-type': 'application/json', 'content-length': String(Buffer.byteLength(payload)) } });
    const chunks = [];
    const res = {
      statusCode: 200, headers: {},
      setHeader(name, value) { this.headers[name.toLowerCase()] = value; },
      getHeader(name) { return this.headers[name.toLowerCase()]; },
      removeHeader(name) { delete this.headers[name.toLowerCase()]; },
      write(chunk) { chunks.push(Buffer.from(chunk)); return true; },
      end(chunk) {
        if (chunk) chunks.push(Buffer.from(chunk));
        const text = Buffer.concat(chunks).toString();
        resolve({ status: this.statusCode, body: text ? JSON.parse(text) : null });
      },
    };
    try { app.handle(req, res, reject); } catch (e) { reject(e); }
  });
}

module.exports = { inject };
