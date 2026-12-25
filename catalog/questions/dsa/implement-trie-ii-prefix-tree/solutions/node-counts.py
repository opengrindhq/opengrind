class Trie:
    def __init__(self):
        # pass: stored copies that go through this node; end: copies that stop here
        self.root = {"pass": 0, "end": 0, "next": {}}

    def _find(self, text):
        node = self.root
        for ch in text:
            if ch not in node["next"]:
                return None  # no stored word ever went this way
            node = node["next"][ch]
        return node

    def insert(self, word):
        node = self.root
        for ch in word:
            node = node["next"].setdefault(ch, {"pass": 0, "end": 0, "next": {}})
            node["pass"] += 1
        node["end"] += 1

    def count_words_equal_to(self, word):
        node = self._find(word)
        ends = 0 if node is None else node["end"]
        return ends

    def count_words_starting_with(self, prefix):
        node = self._find(prefix)
        passes = 0 if node is None else node["pass"]
        return passes

    def erase(self, word):
        node = self.root
        for ch in word:
            node = node["next"][ch]
            node["pass"] -= 1
        node["end"] -= 1
