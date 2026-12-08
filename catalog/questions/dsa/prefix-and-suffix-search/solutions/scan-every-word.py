class WordFilter:
    def __init__(self, words):
        self.words = list(words)

    def f(self, pref, suff):
        best = -1
        for i, w in enumerate(self.words):
            if w.startswith(pref) and w.endswith(suff):
                best = i
        return best
