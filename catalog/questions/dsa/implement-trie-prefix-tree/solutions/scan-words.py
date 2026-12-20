class Trie:
    def __init__(self):
        self.words = []

    def insert(self, word):
        self.words.append(word)

    def search(self, word):
        for i, w in enumerate(self.words):
            if w == word:
                return True
        return False

    def starts_with(self, prefix):
        for i, w in enumerate(self.words):
            if w.startswith(prefix):
                return True
        return False
