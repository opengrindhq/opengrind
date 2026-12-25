class WordFilter:
    def __init__(self, words: list[str]):
        self.best = {}
        for i, w in enumerate(words):
            n = len(w)
            for a in range(1, n + 1):
                prefix = w[:a]
                for b in range(1, n + 1):
                    suffix = w[n - b:]
                    # Words come in index order, so the latest store for a key keeps the largest index.
                    self.best[prefix + "#" + suffix] = i

    def f(self, pref: str, suff: str) -> int:
        return self.best.get(pref + "#" + suff, -1)
