import bisect


class RangeFreqQuery:
    def __init__(self, arr):
        self.positions = {}
        for i, v in enumerate(arr):
            self.positions.setdefault(v, []).append(i)

    def query(self, left, right, value):
        # Wrong on purpose: the upper search stops at right, so a position exactly at right is left out.
        spots = self.positions.get(value, [])
        return bisect.bisect_left(spots, right) - bisect.bisect_left(spots, left)
