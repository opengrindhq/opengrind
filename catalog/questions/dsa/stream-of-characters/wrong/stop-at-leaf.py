class StreamChecker:
    END = "#"

    def __init__(self, words):
        self.trie = {}
        for word in words:
            node = self.trie
            for ch in reversed(word):
                node = node.setdefault(ch, {})
            node[self.END] = True
        self.stream = []

    def query(self, letter):
        # Wrong on purpose: only a walk that ends at a leaf of the tree counts as a match.
        self.stream.append(letter)
        node = self.trie
        for ch in reversed(self.stream):
            nxt = node.get(ch)
            if nxt is None:
                break
            node = nxt
        return node is not self.trie and self.END in node and len(node) == 1
