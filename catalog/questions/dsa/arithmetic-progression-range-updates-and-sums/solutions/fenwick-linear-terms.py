class ProgressionArray:
    def __init__(self, arr):
        self.n = len(arr)
        self.size = self.n + 2
        self.prefix = [0] * (self.n + 1)
        for i, v in enumerate(arr):
            self.prefix[i + 1] = self.prefix[i] + v
        self.sa = [0] * self.size
        self.sb = [0] * self.size
        self.sc = [0] * self.size
        self.sd = [0] * self.size

    def _add(self, tree, i, v):
        while i < self.size:
            tree[i] += v
            i += i & -i

    def _query(self, tree, i):
        s = 0
        while i > 0:
            s += tree[i]
            i -= i & -i
        return s

    def _point(self, j, da, db):
        self._add(self.sa, j, da)
        self._add(self.sb, j, j * da)
        self._add(self.sc, j, db)
        self._add(self.sd, j, (j * (j - 1) // 2) * db)

    def update(self, l, r, val):
        a = val - l
        self._point(l, a, 1)
        self._point(r + 1, -a, -1)

    def _prefix_total(self, x):
        t = x * (x + 1) // 2
        return (self.prefix[x] + (x + 1) * self._query(self.sa, x)
                - self._query(self.sb, x) + t * self._query(self.sc, x)
                - self._query(self.sd, x))

    def range_sum(self, l, r):
        return self._prefix_total(r) - self._prefix_total(l - 1)
