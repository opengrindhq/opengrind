class MapSum:
    def __init__(self):
        self.root = {"next": {}, "total": 0}
        self.values = {}  # the value each full key holds right now

    def insert(self, key, val):
        old = self.values.get(key, 0)
        change = val - old  # an overwrite adds only the difference
        self.values[key] = val
        node = self.root
        node["total"] += change  # the root is on every key's path
        for ch in key:
            if ch not in node["next"]:
                node["next"][ch] = {"next": {}, "total": 0}
            node = node["next"][ch]
            before = node["total"]
            node["total"] = total = before + change

    def sum(self, prefix):
        node = self.root
        for ch in prefix:
            if ch not in node["next"]:
                return 0  # no key goes this way
            node = node["next"][ch]
        return node["total"]
