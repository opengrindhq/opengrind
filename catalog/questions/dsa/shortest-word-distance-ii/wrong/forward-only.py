class WordDistance:
    def __init__(self, words):
        self.positions = {}
        for i, w in enumerate(words):
            self.positions.setdefault(w, []).append(i)

    def shortest(self, word1, word2):
        # Wrong on purpose: only looks for word2 after each place of word1.
        best = 10**9
        for p in self.positions[word1]:
            for q in self.positions[word2]:
                if q > p:
                    best = min(best, q - p)
                    break
        return best
