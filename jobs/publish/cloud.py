"""Cloudflare, over its HTTP API with the standard library: the lease's D1 database, and the Worker that serves the files.

Files go up by Workers static assets' direct upload: a manifest of {path: hash, size}, then only the files Cloudflare doesn't hold.
The hash is ours (formats/shards.json fileHash, from the name), so the files an earlier publish named can be listed again without
reading them. Deploying a Worker version with that manifest is the moment a pointer goes live: all of it, or none.
The token comes from the caller and is only ever put in an Authorization header.
"""
import base64, json, time, urllib.error, urllib.request, uuid
from concurrent.futures import ThreadPoolExecutor

API = "https://api.cloudflare.com/client/v4"
WORKER = "export default { fetch() { return new Response('not found', { status: 404 }); } };\n"
COMPATIBILITY = "2026-11-01"
AGENT = "opengrind-publisher"  # the edge refuses the library default


class CloudError(Exception):
    pass


class AfterLive(CloudError):
    """The new version is live but a step after it failed: the caller must still read it back."""


class Cloud:
    def __init__(self, account, token):
        self.account, self._token = account, token

    def _call(self, method, path, data=None, headers=None, token=None, tries=4):
        headers = {"Authorization": "Bearer " + (token or self._token), "User-Agent": AGENT, **(headers or {})}
        for attempt in range(tries):
            request = urllib.request.Request(API + path, method=method, data=data, headers=headers)
            try:
                with urllib.request.urlopen(request, timeout=120) as reply:
                    return json.loads(reply.read() or b"{}")
            except urllib.error.HTTPError as e:
                body = e.read()
                if e.code in (429, 500, 502, 503, 504) and attempt < tries - 1:
                    time.sleep(2 ** attempt)
                    continue
                try:
                    errors = json.loads(body).get("errors")
                except ValueError:
                    errors = body[:200]
                raise CloudError(f"{method} {path.split('?')[0]}: {e.code} {errors}") from None
            except (urllib.error.URLError, TimeoutError) as e:
                if attempt == tries - 1:
                    raise CloudError(f"{method} {path.split('?')[0]}: {e}") from None
                time.sleep(2 ** attempt)

    def json(self, method, path, body=None):
        return self._call(method, f"/accounts/{self.account}{path}", None if body is None else json.dumps(body).encode(), {"Content-Type": "application/json"})

    def subdomain(self):
        return self.json("GET", "/workers/subdomain")["result"]["subdomain"]

    # --- D1, for the lease ---------------------------------------------------------------------------------------

    def d1_backend(self, name, create=False):
        """The lease's database. A missing one is an error, not a new empty one: the lease would then hold nothing against a run elsewhere."""
        found = [d for d in self.json("GET", "/d1/database?name=" + name)["result"] if d["name"] == name]
        if not found and not create:
            raise CloudError(f"the lease database {name} doesn't exist on this account; make it once with publish.py --setup")
        uuid_ = found[0]["uuid"] if found else self.json("POST", "/d1/database", {"name": name})["result"]["uuid"]
        return D1Backend(self, uuid_)

    def d1_find(self, name):
        """A database by name, or None. The community database is read, never made, here: it belongs to the Worker that writes it."""
        found = [d for d in self.json("GET", "/d1/database?name=" + name)["result"] if d["name"] == name]
        return D1Backend(self, found[0]["uuid"]) if found else None

    # --- the files Worker ----------------------------------------------------------------------------------------

    def deploy(self, worker, files, headers_text, say=print):
        """files: {"/path": {"hash": 32 hex, "size": n, "source": bytes, a Path, the URL it can be fetched from, or a function that returns the bytes (called only for a file the edge lacks), "type": media type}}. Makes the Worker serve exactly these."""
        manifest = {path: {"hash": f["hash"], "size": f["size"]} for path, f in files.items()}
        session = self.json("POST", f"/workers/scripts/{worker}/assets-upload-session", {"manifest": manifest})["result"]
        by_hash = {f["hash"]: f for f in files.values()}
        buckets = session.get("buckets") or []
        say(f"upload: {sum(len(b) for b in buckets)} of {len(by_hash)} files are new")
        completion = session["jwt"]

        def send(bucket):
            boundary = uuid.uuid4().hex
            parts = []
            for h in bucket:
                f = by_hash[h]
                source = f["source"]
                content = source if isinstance(source, bytes) else fetch(source) if isinstance(source, str) else source() if callable(source) else source.read_bytes()
                if content is None:
                    raise CloudError(f"{source} is gone, and the version being published still names it")
                parts.append(f'--{boundary}\r\nContent-Disposition: form-data; name="{h}"; filename="{h}"\r\nContent-Type: {f["type"]}\r\n\r\n'.encode() + base64.b64encode(content) + b"\r\n")
            body = b"".join(parts) + f"--{boundary}--\r\n".encode()
            return self._call("POST", f"/accounts/{self.account}/workers/assets/upload?base64=true", body, {"Content-Type": "multipart/form-data; boundary=" + boundary}, token=session["jwt"])

        with ThreadPoolExecutor(4) as pool:
            for done, reply in enumerate(pool.map(send, buckets), 1):
                completion = reply.get("result", {}).get("jwt") or completion
                if done % 10 == 0 or done == len(buckets):
                    say(f"upload: {done} of {len(buckets)} batches")
        metadata = {"main_module": "worker.js", "compatibility_date": COMPATIBILITY,
                    "assets": {"jwt": completion, "config": {"not_found_handling": "none", "_headers": headers_text}}}
        boundary = uuid.uuid4().hex
        body = (f'--{boundary}\r\nContent-Disposition: form-data; name="metadata"\r\nContent-Type: application/json\r\n\r\n{json.dumps(metadata)}\r\n'
                f'--{boundary}\r\nContent-Disposition: form-data; name="worker.js"; filename="worker.js"\r\nContent-Type: application/javascript+module\r\n\r\n{WORKER}\r\n'
                f'--{boundary}--\r\n').encode()
        self._call("PUT", f"/accounts/{self.account}/workers/scripts/{worker}", body, {"Content-Type": "multipart/form-data; boundary=" + boundary})
        try:
            self.json("POST", f"/workers/scripts/{worker}/subdomain", {"enabled": True, "previews_enabled": False})
        except CloudError as e:
            raise AfterLive(f"the version is live, but turning on its address failed: {e}") from None


class D1Backend:
    def __init__(self, cloud, database):
        self.cloud, self.database = cloud, database

    def run(self, sql, params=()):
        reply = self.cloud.json("POST", f"/d1/database/{self.database}/raw", {"sql": sql, "params": list(params)})["result"][0]
        return reply.get("results", {}).get("rows", []), reply.get("meta", {}).get("changes", 0)


def status(url):
    """The HTTP status a HEAD of `url` gets, or 0 when the host can't be reached."""
    try:
        with urllib.request.urlopen(urllib.request.Request(url, method="HEAD", headers={"User-Agent": AGENT}), timeout=60) as reply:
            return reply.status
    except urllib.error.HTTPError as e:
        return e.code
    except (urllib.error.URLError, TimeoutError):
        return 0


def fetch(url, tries=3):
    """A public GET, for reading what is live. Returns the bytes, or None for a 404."""
    for attempt in range(tries):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers={"Cache-Control": "no-cache", "User-Agent": AGENT}), timeout=60) as reply:
                return reply.read()
        except urllib.error.HTTPError as e:
            if e.code == 404:
                return None
            if attempt == tries - 1:
                raise CloudError(f"GET {url}: {e.code}") from None
        except (urllib.error.URLError, TimeoutError) as e:
            if attempt == tries - 1:
                raise CloudError(f"GET {url}: {e}") from None
        time.sleep(2 ** attempt)
