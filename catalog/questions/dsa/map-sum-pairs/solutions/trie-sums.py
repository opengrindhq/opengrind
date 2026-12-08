class MapSum:
    def __init__(self):
        self.root = {"next": {}, "total": 0}
        self.values = {}  # the value each full key holds right now

    def insert(self, key, val):
        delta = val - self.values.get(key, 0)
        self.values[key] = val
        node = self.root
        node["total"] += delta
        for ch in key:
            if ch not in node["next"]:
                node["next"][ch] = {"next": {}, "total": 0}
            node = node["next"][ch]
            node["total"] += delta

    def sum(self, prefix):
        node = self.root
        for ch in prefix:
            node = node["next"].get(ch)
            if node is None:
                return 0
        return node["total"]
