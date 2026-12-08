class WordDistance:
    def __init__(self, words):
        self.positions = {}
        for i, w in enumerate(words):
            self.positions.setdefault(w, []).append(i)

    def shortest(self, word1, word2):
        a, b = self.positions[word1], self.positions[word2]
        best = 10**9
        i = j = 0
        while i < len(a) and j < len(b):
            best = min(best, abs(a[i] - b[j]))
            # The earlier place can only get closer to a later partner by moving on.
            if a[i] < b[j]:
                i += 1
            else:
                j += 1
        return best
