class Trie:
    def __init__(self):
        self.words = []

    def insert(self, word):
        self.words.append(word)

    def count_words_equal_to(self, word):
        return self.words.count(word)

    def count_words_starting_with(self, prefix):
        return sum(1 for w in self.words if w.startswith(prefix))

    def erase(self, word):
        self.words.remove(word)
