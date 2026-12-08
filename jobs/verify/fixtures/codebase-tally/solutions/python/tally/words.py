from tally.split import words_of


class Tally:
    def __init__(self):
        self.counts = {}
        self.added = 0

    def add(self, text):
        for word in words_of(text):
            self.counts[word.lower()] = self.counts.get(word.lower(), 0) + 1
            self.added += 1

    def count(self, word):
        return self.counts.get(word.lower(), 0)

    def total(self):
        return self.added
