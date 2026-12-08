class WordFilter:
    def __init__(self, words: list[str]):
        self.best = {}
        for i, w in enumerate(words):
            n = len(w)
            for a in range(1, n + 1):
                for b in range(1, n + 1):
                    # Words come in index order, so the latest store for a key keeps the largest index.
                    self.best[w[:a] + "#" + w[n - b:]] = i

    def f(self, pref: str, suff: str) -> int:
        return self.best.get(pref + "#" + suff, -1)
