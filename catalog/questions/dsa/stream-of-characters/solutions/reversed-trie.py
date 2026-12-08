class StreamChecker:
    END = "#"  # letters are lowercase, so this key can't clash with one

    def __init__(self, words):
        # Each word is stored backwards, so a match starts at the newest letter and reads toward older ones.
        self.trie = {}
        for word in words:
            node = self.trie
            for ch in reversed(word):
                node = node.setdefault(ch, {})
            node[self.END] = True
        self.stream = []

    def query(self, letter):
        self.stream.append(letter)
        node = self.trie
        for ch in reversed(self.stream):
            node = node.get(ch)
            if node is None:
                return False
            if self.END in node:
                return True
        return False
