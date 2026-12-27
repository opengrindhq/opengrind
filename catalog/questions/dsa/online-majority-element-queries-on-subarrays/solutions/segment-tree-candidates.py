from bisect import bisect_left, bisect_right


class MajorityChecker:
    def __init__(self, arr: list[int]):
        self.size = 1
        while self.size < len(arr):
            self.size *= 2
        # Each node keeps what is left of its stretch after pairing off different values:
        # one value, and how many extra copies of it. The children of a node are 2 * node and 2 * node + 1.
        self.value = [0] * (2 * self.size)
        self.extra = [0] * (2 * self.size)
        for i, x in enumerate(arr):
            self.value[self.size + i] = x
            self.extra[self.size + i] = 1
        for node in range(self.size - 1, 0, -1):
            self._pull(node)
        # Where each value appears, in increasing order.
        self.positions: dict[int, list[int]] = {}
        for i, x in enumerate(arr):
            self.positions.setdefault(x, []).append(i)

    def _pull(self, node: int) -> None:
        # Fill a node from its two children.
        a, b = 2 * node, 2 * node + 1
        joined = self._merge(self.value[a], self.extra[a], self.value[b], self.extra[b])
        self.value[node], self.extra[node] = joined

    @staticmethod
    def _merge(v1: int, e1: int, v2: int, e2: int) -> tuple[int, int]:
        # Equal values add up. Different values cancel one for one, and the larger side keeps the rest.
        if e1 == 0:
            return v2, e2
        if e2 == 0:
            return v1, e1
        if v1 == v2:
            return v1, e1 + e2
        if e1 >= e2:
            return v1, e1 - e2
        return v2, e2 - e1

    def query(self, left: int, right: int, threshold: int) -> int:
        candidate, candidate_extra = 0, 0
        lo, hi = left + self.size, right + self.size + 1
        # Climb from the leaves. Take a node whole when its parent would reach outside the window.
        while lo < hi:
            if lo % 2 == 1:
                taken = lo
                merged = self._merge(candidate, candidate_extra, self.value[taken], self.extra[taken])
                candidate, candidate_extra = merged
                lo += 1
            if hi % 2 == 1:
                hi -= 1
                taken = hi
                merged = self._merge(candidate, candidate_extra, self.value[taken], self.extra[taken])
                candidate, candidate_extra = merged
            lo //= 2
            hi //= 2
        # No other value can reach the threshold, so counting this one settles it.
        pos = self.positions.get(candidate, [])
        first = bisect_left(pos, left)
        past = bisect_right(pos, right)
        occurrences = past - first
        return candidate if occurrences >= threshold else -1
