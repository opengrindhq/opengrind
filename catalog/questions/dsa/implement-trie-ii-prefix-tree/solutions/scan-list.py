class Trie:
    def __init__(self):
        self.words = []

    def insert(self, word):
        self.words.append(word)

    def count_words_equal_to(self, word):
        matches = []
        for i, stored in enumerate(self.words):
            if stored == word:
                matches.append(i)
        return len(matches)

    def count_words_starting_with(self, prefix):
        matches = []
        for i, stored in enumerate(self.words):
            if stored.startswith(prefix):
                matches.append(i)
        return len(matches)

    def erase(self, word):
        self.words.remove(word)  # takes out one copy only
