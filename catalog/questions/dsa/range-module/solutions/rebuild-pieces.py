class RangeModule:
    def __init__(self):
        self.pieces = []  # sorted (start, end) pairs, each one a stretch that is fully tracked

    def add_range(self, left, right):
        # Keep the stretches that are clearly apart; merge every stretch that overlaps or touches the new range.
        low, high = left, right  # the new range, which grows as stretches join it
        old, kept = self.pieces, []
        for start, end in old:
            if end < low or start > high:
                kept.append((start, end))
            else:
                low, high = min(low, start), max(high, end)
        kept.append((low, high))
        self.pieces = sorted(kept)

    def query_range(self, left, right):
        return any(start <= left and right <= end for start, end in self.pieces)

    def remove_range(self, left, right):
        old, kept = self.pieces, []
        for start, end in old:
            if end <= left or start >= right:
                kept.append((start, end))
                continue
            if start < left:
                kept.append((start, left))
            if end > right:
                kept.append((right, end))
        self.pieces = sorted(kept)
