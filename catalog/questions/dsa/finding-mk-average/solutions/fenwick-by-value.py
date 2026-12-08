from collections import deque

LIMIT = 100_000  # the largest value a number can take


class MKAverage:
    def __init__(self, m, k):
        self.m = m
        self.k = k
        self.window = deque()
        self.total = 0
        self.counts = [0] * (LIMIT + 1)  # Fenwick tree: how many numbers in the window per range
        self.sums = [0] * (LIMIT + 1)  # Fenwick tree: the sum of those numbers

    def _update(self, value, change):
        i = value
        while i <= LIMIT:
            self.counts[i] += change
            self.sums[i] += change * value
            i += i & -i

    def _sum_smallest(self, c):
        # Walk down the tree to the largest value whose numbers are fewer than c, then fill in from the next value.
        pos = count = total = 0
        step = 1 << 16
        while step:
            nxt = pos + step
            if nxt <= LIMIT and count + self.counts[nxt] < c:
                pos = nxt
                count += self.counts[nxt]
                total += self.sums[nxt]
            step >>= 1
        return total + (c - count) * (pos + 1)

    def add_element(self, num):
        self.window.append(num)
        self.total += num
        self._update(num, 1)
        if len(self.window) > self.m:
            old = self.window.popleft()
            self.total -= old
            self._update(old, -1)

    def calculate_m_k_average(self):
        if len(self.window) < self.m:
            return -1
        small = self._sum_smallest(self.k)
        large = self.total - self._sum_smallest(self.m - self.k)
        return (self.total - small - large) // (self.m - 2 * self.k)
