class WordDistance:
    def __init__(self, words):
        self.first = {}
        for i, w in enumerate(words):
            self.first.setdefault(w, i)

    def shortest(self, word1, word2):
        # Wrong on purpose: only the first place of each word is ever compared.
        return abs(self.first[word1] - self.first[word2])
