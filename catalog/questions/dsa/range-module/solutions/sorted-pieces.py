from bisect import bisect_left, bisect_right


class RangeModule:
    def __init__(self):
        # Piece i runs from starts[i] to ends[i]. Pieces are sorted and never overlap or touch.
        self.starts = []
        self.ends = []

    def add_range(self, left, right):
        # Pieces from the first one ending at or after left, up to the last one starting at or before right,
        # overlap or touch the new range. They are replaced by a single piece.
        i = bisect_left(self.ends, left)
        j = bisect_right(self.starts, right)
        start, end = left, right
        if i < j:
            last = j - 1
            start = min(left, self.starts[i])
            end = max(right, self.ends[last])
        self.starts[i:j] = [start]
        self.ends[i:j] = [end]

    def query_range(self, left, right):
        k = bisect_right(self.starts, left) - 1
        return k >= 0 and self.ends[k] >= right

    def remove_range(self, left, right):
        i = bisect_right(self.ends, left)  # first piece that ends after left
        j = bisect_left(self.starts, right)  # pieces before j start before right
        new_starts, new_ends = [], []
        if i < j:
            last = j - 1
            if self.starts[i] < left:
                new_starts.append(self.starts[i])
                new_ends.append(left)
            if self.ends[last] > right:
                new_starts.append(right)
                new_ends.append(self.ends[last])
        self.starts[i:j] = new_starts
        self.ends[i:j] = new_ends
