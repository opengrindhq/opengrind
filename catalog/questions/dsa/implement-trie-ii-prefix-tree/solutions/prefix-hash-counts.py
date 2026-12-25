class Trie:
    def __init__(self):
        self.equal = {}  # whole word -> stored copies of it
        self.prefixes = {}  # prefix -> stored copies that start with it

    def _change(self, word, step):
        self.equal[word] = self.equal.get(word, 0) + step
        for end in range(1, len(word) + 1):
            p = word[:end]
            self.prefixes[p] = self.prefixes.get(p, 0) + step

    def insert(self, word):
        self._change(word, 1)

    def count_words_equal_to(self, word):
        if word not in self.equal:
            return 0
        return self.equal[word]

    def count_words_starting_with(self, prefix):
        if prefix not in self.prefixes:
            return 0
        return self.prefixes[prefix]

    def erase(self, word):
        self._change(word, -1)
