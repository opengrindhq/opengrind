class WordFilter:
    def __init__(self, words):
        # Wrong on purpose: a pair keeps the first word that fits it, not the latest.
        self.best = {}
        for i, w in enumerate(words):
            n = len(w)
            for a in range(1, n + 1):
                for b in range(1, n + 1):
                    self.best.setdefault(w[:a] + "#" + w[n - b:], i)

    def f(self, pref, suff):
        return self.best.get(pref + "#" + suff, -1)
