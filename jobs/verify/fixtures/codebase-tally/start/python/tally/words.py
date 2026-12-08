from tally.split import words_of


class Tally:
    def __init__(self):
        self.counts = {}

    def add(self, text):
        for word in words_of(text):
            self.counts[word] = self.counts.get(word, 0) + 1

    def count(self, word):
        return self.counts[word.lower()]
