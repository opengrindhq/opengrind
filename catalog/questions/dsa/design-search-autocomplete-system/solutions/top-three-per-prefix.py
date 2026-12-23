class Node:
    def __init__(self):
        self.next, self.best = {}, []  # best: the best three stored sentences that start with this node's letters


class AutocompleteSystem:
    def __init__(self, sentences, times):
        self.counts = {}
        self.root = Node()
        self.typed = ""
        self.node = self.root  # where the typed text leads, or None when no stored sentence starts with it
        for i in range(len(sentences)):
            self.add(sentences[i], times[i])

    def add(self, sentence, extra):
        self.counts[sentence] = self.counts.get(sentence, 0) + extra
        node = self.root
        # Only this sentence's count changed, so only the lists on its own path can change.
        for ch in sentence:
            if ch not in node.next:
                node.next[ch] = Node()
            node = node.next[ch]
            # A set, so a sentence already in the list is not added twice.
            node.best = sorted({*node.best, sentence}, key=lambda s: (-self.counts[s], s))[:3]

    def input(self, c):
        if c == "#":
            self.add(self.typed, 1)
            self.typed = ""
            self.node = self.root
            return []
        self.typed += c
        if self.node is not None:
            self.node = self.node.next.get(c)
        if self.node is None:
            return []
        return list(self.node.best)
