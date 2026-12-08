class WordDistance:
    def __init__(self, words):
        self.words = words

    def shortest(self, word1, word2):
        # Reads the whole list again on every question.
        best, last1, last2 = len(self.words), None, None
        for i, w in enumerate(self.words):
            if w == word1:
                last1 = i
                if last2 is not None:
                    best = min(best, i - last2)
            elif w == word2:
                last2 = i
                if last1 is not None:
                    best = min(best, i - last1)
        return best
