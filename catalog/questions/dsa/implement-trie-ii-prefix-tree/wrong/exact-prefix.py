class Trie:
    # Wrong on purpose: a prefix only counts the copies of a word that equals it exactly.
    def __init__(self):
        self.counts = {}

    def insert(self, word):
        self.counts[word] = self.counts.get(word, 0) + 1

    def count_words_equal_to(self, word):
        return self.counts.get(word, 0)

    def count_words_starting_with(self, prefix):
        return self.counts.get(prefix, 0)

    def erase(self, word):
        self.counts[word] -= 1
