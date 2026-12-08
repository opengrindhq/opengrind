from bisect import bisect_right


class CountIntervals:
    def __init__(self):
        # Stored intervals, sorted and disjoint. starts holds their left ends in order and end_of maps
        # each left end to its right end; bisect finds the spot and one insert or slice makes room.
        self.starts = []
        self.end_of = {}
        self.total = 0

    def add(self, left, right):
        starts, end_of = self.starts, self.end_of
        p = bisect_right(starts, left) - 1  # last stored interval starting at or before left
        first = p if p >= 0 and end_of[starts[p]] >= left else p + 1  # first one that reaches left
        last = bisect_right(starts, right)  # stored intervals before last start at or before right
        if first == last:
            starts.insert(first, left)
            end_of[left] = right
            self.total += right - left + 1
            return
        lo = min(left, starts[first])
        hi = max(right, end_of[starts[last - 1]])
        removed = 0
        for s in starts[first:last]:
            removed += end_of.pop(s) - s + 1
        starts[first:last] = [lo]
        end_of[lo] = hi
        self.total += hi - lo + 1 - removed

    def count(self):
        return self.total
