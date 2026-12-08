from tally.split import words_of


class Tally:
    def __init__(self):
        self.seen = []

    def add(self, text):
        self.seen.extend(word.lower() for word in words_of(text))

    def count(self, word):
        return self.seen.count(word.lower())

    def total(self):
        return len(self.seen)
