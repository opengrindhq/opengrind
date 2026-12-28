from bisect import bisect_left, bisect_right


class CountIntervals:
    def __init__(self):
        # Piece i runs from starts[i] to ends[i]. Pieces are sorted, and no two share an integer.
        self.starts = []
        self.ends = []
        self.total = 0  # how many integers the pieces hold

    def add(self, left, right):
        starts, ends = self.starts, self.ends
        first = bisect_left(ends, left)  # first piece that ends at left or later
        stop = bisect_right(starts, right)  # first piece that starts after right
        if first == stop:
            gained = right - left + 1
            starts.insert(first, left)
            ends.insert(first, right)
        else:
            last = stop - 1
            lo = min(left, starts[first])
            hi = max(right, ends[last])
            removed = 0
            for i in range(first, stop):
                removed += ends[i] - starts[i] + 1
            joined = hi - lo + 1
            gained = joined - removed
            starts[first:stop] = [lo]
            ends[first:stop] = [hi]
        self.total += gained

    def count(self):
        return self.total
