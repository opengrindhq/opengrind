from bisect import bisect_left, bisect_right


class MajorityChecker:
    def __init__(self, arr: list[int]):
        self.size = 1
        while self.size < len(arr):
            self.size *= 2
        # Each node holds a candidate value and a count from pairing off different values inside its range.
        self.value = [0] * (2 * self.size)
        self.count = [0] * (2 * self.size)
        for i, x in enumerate(arr):
            self.value[self.size + i] = x
            self.count[self.size + i] = 1
        for node in range(self.size - 1, 0, -1):
            self._pull(node)
        self.positions: dict[int, list[int]] = {}
        for i, x in enumerate(arr):
            self.positions.setdefault(x, []).append(i)

    def _pull(self, node: int) -> None:
        self.value[node], self.count[node] = self._merge(
            self.value[2 * node], self.count[2 * node], self.value[2 * node + 1], self.count[2 * node + 1]
        )

    @staticmethod
    def _merge(v1: int, c1: int, v2: int, c2: int) -> tuple[int, int]:
        # Equal values add up. Different values cancel one each, and the survivor keeps the rest.
        if c1 == 0:
            return v2, c2
        if c2 == 0:
            return v1, c1
        if v1 == v2:
            return v1, c1 + c2
        if c1 >= c2:
            return v1, c1 - c2
        return v2, c2 - c1

    def query(self, left: int, right: int, threshold: int) -> int:
        value, count = 0, 0
        lo, hi = left + self.size, right + self.size + 1
        while lo < hi:
            if lo & 1:
                value, count = self._merge(value, count, self.value[lo], self.count[lo])
                lo += 1
            if hi & 1:
                hi -= 1
                value, count = self._merge(value, count, self.value[hi], self.count[hi])
            lo >>= 1
            hi >>= 1
        # The candidate is the only value that can reach the threshold, so one count settles it.
        pos = self.positions.get(value, [])
        occurrences = bisect_right(pos, right) - bisect_left(pos, left)
        return value if occurrences >= threshold else -1
