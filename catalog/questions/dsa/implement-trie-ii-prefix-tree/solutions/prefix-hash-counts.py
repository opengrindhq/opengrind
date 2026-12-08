class Trie:
    def __init__(self):
        self.equal = {}
        self.prefixes = {}

    def _change(self, word, step):
        self.equal[word] = self.equal.get(word, 0) + step
        for end in range(1, len(word) + 1):
            p = word[:end]
            self.prefixes[p] = self.prefixes.get(p, 0) + step

    def insert(self, word):
        self._change(word, 1)

    def count_words_equal_to(self, word):
        return self.equal.get(word, 0)

    def count_words_starting_with(self, prefix):
        return self.prefixes.get(prefix, 0)

    def erase(self, word):
        self._change(word, -1)
