class ProgressionArray:
    def __init__(self, arr):
        self.n = len(arr)
        self.size = self.n + 2
        self.prefix = [0] * (self.n + 1)
        for i, v in enumerate(arr):
            self.prefix[i + 1] = self.prefix[i] + v
        self.constant_sum = [0] * self.size
        self.constant_away = [0] * self.size
        self.position_sum = [0] * self.size
        self.position_away = [0] * self.size

    # Each of the four is a Fenwick tree over the positions where changes were made.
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
        self._add(self.constant_sum, j, da)
        self._add(self.constant_away, j, j * da)
        self._add(self.position_sum, j, db)
        self._add(self.position_away, j, (j * (j - 1) // 2) * db)

    def update(self, l, r, val):
        a = val - l
        self._point(l, a, 1)
        self._point(r + 1, -a, -1)

    def _prefix_total(self, x):
        # Count every change from position 0, then take away the positions before it.
        cells, t = x + 1, x * (x + 1) // 2
        c_sum = self._query(self.constant_sum, x)
        c_away = self._query(self.constant_away, x)
        p_sum = self._query(self.position_sum, x)
        p_away = self._query(self.position_away, x)
        constant_part = cells * c_sum - c_away
        position_part = t * p_sum - p_away
        total = self.prefix[x] + constant_part + position_part
        return total

    def range_sum(self, l, r):
        up_to_r = self._prefix_total(r)
        before_l = self._prefix_total(l - 1)
        return up_to_r - before_l
