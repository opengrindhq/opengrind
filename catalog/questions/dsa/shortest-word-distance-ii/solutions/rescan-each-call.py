class WordDistance:
    def __init__(self, words):
        self.words = words

    def shortest(self, word1, word2):
        # Reads the whole list again on every question.
        best, last1, last2 = len(self.words), None, None
        for i, word in enumerate(self.words):
            if word == word1:
                last1 = i
                if last2 is not None:
                    gap = i - last2
                    best = min(best, gap)
            elif word == word2:
                last2 = i
                if last1 is not None:
                    gap = i - last1
                    best = min(best, gap)
        return best
