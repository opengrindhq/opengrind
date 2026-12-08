class RangeModule:
    # Wrong on purpose: on add, only stretches that overlap the new range are merged, so touching ones stay apart.
    def __init__(self):
        self.pieces = []

    def add_range(self, left, right):
        kept = []
        for start, end in self.pieces:
            if end <= left or start >= right:
                kept.append((start, end))
            else:
                left, right = min(left, start), max(right, end)
        kept.append((left, right))
        self.pieces = sorted(kept)

    def query_range(self, left, right):
        return any(start <= left and right <= end for start, end in self.pieces)

    def remove_range(self, left, right):
        kept = []
        for start, end in self.pieces:
            if end <= left or start >= right:
                kept.append((start, end))
                continue
            if start < left:
                kept.append((start, left))
            if end > right:
                kept.append((right, end))
        self.pieces = sorted(kept)
