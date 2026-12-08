class Trie:
    # Wrong on purpose: keeps each word once, so repeated copies disappear.
    def __init__(self):
        self.words = set()

    def insert(self, word):
        self.words.add(word)

    def count_words_equal_to(self, word):
        return 1 if word in self.words else 0

    def count_words_starting_with(self, prefix):
        return sum(1 for w in self.words if w.startswith(prefix))

    def erase(self, word):
        self.words.discard(word)
