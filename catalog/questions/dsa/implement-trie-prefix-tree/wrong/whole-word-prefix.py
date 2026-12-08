class Trie:
    # Wrong on purpose: starts_with only accepts a prefix that is itself a stored word.
    def __init__(self):
        self.words = set()

    def insert(self, word):
        self.words.add(word)

    def search(self, word):
        return word in self.words

    def starts_with(self, prefix):
        return prefix in self.words
