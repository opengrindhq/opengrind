from collections import defaultdict, deque

LIMIT = 100_000  # the largest value a number can take
STEPS = [1 << bit for bit in range(16, -1, -1)]  # 65536, 32768, ... 2, 1


class MKAverage:
    def __init__(self, m, k):
        self.m = m
        self.k = k
        self.window = deque()
        self.total = 0
        self.counts = defaultdict(int)  # Fenwick tree: how many of the window's numbers each block holds
        self.sums = defaultdict(int)  # Fenwick tree: what those numbers add up to

    def _update(self, value, change):
        worth = change * value
        i = value
        while i <= LIMIT:
            self.counts[i] += change
            self.sums[i] += worth
            i += i & -i

    def _sum_smallest(self, c):
        # Take every block that keeps the count below c. The next value fills the places left.
        pos = count = taken = 0
        for step in STEPS:
            nxt = pos + step
            if nxt <= LIMIT and count + self.counts.get(nxt, 0) < c:
                count += self.counts.get(nxt, 0)
                taken += self.sums.get(nxt, 0)
                pos = nxt
        value = pos + 1
        rest = (c - count) * value
        smallest = taken + rest
        return smallest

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
        middle = self.total - small - large
        kept = self.m - 2 * self.k
        return middle // kept
