import bisect


class RangeFreqQuery:
    def __init__(self, arr):
        self.positions = {}  # value -> its positions, in increasing order
        for i, v in enumerate(arr):
            self.positions.setdefault(v, []).append(i)

    def query(self, left, right, value):
        spots = self.positions.get(value, [])
        # Positions at most right, minus positions before left, are the positions inside the range.
        return bisect.bisect_right(spots, right) - bisect.bisect_left(spots, left)
