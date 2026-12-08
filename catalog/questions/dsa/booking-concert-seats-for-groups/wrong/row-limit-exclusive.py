class ConcertHall:
    # Wrong on purpose: gather looks only at rows before max_row, so the row numbered max_row is never used.
    def __init__(self, n: int, m: int):
        self.m = m
        self.next_free = [0] * n
        self.first_open = 0
        self.size = 1
        while self.size < n:
            self.size *= 2
        self.best = [0] * (2 * self.size)
        self.total = [0] * (2 * self.size)
        for r in range(n):
            self.best[self.size + r] = m
            self.total[self.size + r] = m
        for i in range(self.size - 1, 0, -1):
            self.pull(i)

    def pull(self, i: int) -> None:
        self.best[i] = max(self.best[2 * i], self.best[2 * i + 1])
        self.total[i] = self.total[2 * i] + self.total[2 * i + 1]

    def set_row(self, r: int) -> None:
        i = self.size + r
        self.best[i] = self.total[i] = self.m - self.next_free[r]
        i //= 2
        while i:
            self.pull(i)
            i //= 2

    def first_fit(self, node: int, lo: int, hi: int, k: int, limit: int) -> int:
        if lo > limit or self.best[node] < k:
            return -1
        if lo == hi:
            return lo
        mid = (lo + hi) // 2
        found = self.first_fit(2 * node, lo, mid, k, limit)
        if found == -1:
            found = self.first_fit(2 * node + 1, mid + 1, hi, k, limit)
        return found

    def empty_upto(self, limit: int) -> int:
        lo, hi = self.size, self.size + limit + 1
        total = 0
        while lo < hi:
            if lo & 1:
                total += self.total[lo]
                lo += 1
            if hi & 1:
                hi -= 1
                total += self.total[hi]
            lo //= 2
            hi //= 2
        return total

    def gather(self, k: int, max_row: int) -> list[int]:
        r = self.first_fit(1, 0, self.size - 1, k, max_row - 1)
        if r == -1:
            return []
        seat = self.next_free[r]
        self.next_free[r] += k
        self.set_row(r)
        return [r, seat]

    def scatter(self, k: int, max_row: int) -> bool:
        if self.empty_upto(max_row) < k:
            return False
        need = k
        while need > 0:
            while self.next_free[self.first_open] == self.m:
                self.first_open += 1
            r = self.first_open
            take = min(need, self.m - self.next_free[r])
            self.next_free[r] += take
            need -= take
            self.set_row(r)
        return True
