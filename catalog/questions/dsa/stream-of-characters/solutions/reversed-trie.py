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
        for length in range(1, len(self.stream) + 1):
            start = len(self.stream) - length
            ch = self.stream[start]  # the newest letter first, then older ones
            child = node.get(ch)
            if child is None:
                return False  # no word ends with these letters, so no longer ending can match
            node = child
            if self.END in node:
                return True
        return False
