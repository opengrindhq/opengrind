import json, sys, os, itertools
from http.server import BaseHTTPRequestHandler, HTTPServer
OUT = sys.argv[2]; os.makedirs(OUT, exist_ok=True)
counter = itertools.count()
class H(BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def do_GET(self):
        body = json.dumps({"data":[{"id":"fake"}]}).encode()
        self.send_response(200); self.send_header("Content-Type","application/json"); self.send_header("Content-Length",str(len(body))); self.end_headers(); self.wfile.write(body)
    def do_POST(self):
        n = int(self.headers.get("Content-Length", 0)); req = json.loads(self.rfile.read(n))
        i = next(counter)
        sysmsg = " ".join(m["content"] if isinstance(m["content"], str) else json.dumps(m["content"]) for m in req["messages"] if m["role"]=="system")
        if "role-playing someone learning" in sysmsg or "role-playing" in sysmsg:
            role="learner"; text=json.dumps({"say":"Hi. Okay, I'm ready.","code":None,"runTests":False})
        else:
            role="talker"; text="[END] Okay, bye for now."
        json.dump(req, open(f"{OUT}/{i:03d}-{role}.json","w"), indent=1)
        if req.get("stream"):
            self.send_response(200); self.send_header("Content-Type","text/event-stream"); self.end_headers()
            chunk={"id":"x","object":"chat.completion.chunk","choices":[{"index":0,"delta":{"role":"assistant","content":text},"finish_reason":None}]}
            self.wfile.write(f"data: {json.dumps(chunk)}\n\n".encode())
            fin={"id":"x","object":"chat.completion.chunk","choices":[{"index":0,"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":1,"completion_tokens":1,"total_tokens":2}}
            self.wfile.write(f"data: {json.dumps(fin)}\n\ndata: [DONE]\n\n".encode())
        else:
            body=json.dumps({"id":"x","object":"chat.completion","choices":[{"index":0,"message":{"role":"assistant","content":text},"finish_reason":"stop"}],"usage":{"prompt_tokens":1,"completion_tokens":1,"total_tokens":2}}).encode()
            self.send_response(200); self.send_header("Content-Type","application/json"); self.send_header("Content-Length",str(len(body))); self.end_headers(); self.wfile.write(body)
HTTPServer(("127.0.0.1", int(sys.argv[1])), H).serve_forever()
