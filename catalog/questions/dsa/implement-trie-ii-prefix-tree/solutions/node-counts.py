class Trie:
    def __init__(self):
        self.root = {"pass": 0, "end": 0, "next": {}}

    def _find(self, text):
        node = self.root
        for ch in text:
            node = node["next"].get(ch)
            if node is None:
                return None
        return node

    def insert(self, word):
        node = self.root
        for ch in word:
            node = node["next"].setdefault(ch, {"pass": 0, "end": 0, "next": {}})
            node["pass"] += 1
        node["end"] += 1

    def count_words_equal_to(self, word):
        node = self._find(word)
        return 0 if node is None else node["end"]

    def count_words_starting_with(self, prefix):
        node = self._find(prefix)
        return 0 if node is None else node["pass"]

    def erase(self, word):
        node = self.root
        for ch in word:
            node = node["next"][ch]
            node["pass"] -= 1
        node["end"] -= 1
