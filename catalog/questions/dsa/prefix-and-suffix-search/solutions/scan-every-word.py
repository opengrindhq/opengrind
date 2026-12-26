class WordFilter:
    def __init__(self, words):
        self.words = list(words)

    def f(self, pref, suff):
        best = -1
        for i, w in enumerate(self.words):
            starts = w.startswith(pref)
            ends = w.endswith(suff)
            if starts and ends:
                best = i  # words come in index order, so a later fit is a larger index
        return best
