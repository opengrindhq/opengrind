import bisect


class SummaryRanges:
    def __init__(self):
        self.starts = []  # sorted: the first number of each range
        self.ends = []    # the last number of each range, in the same order

    def add_num(self, value: int) -> None:
        # The last range that starts at or before value, or -1 if there is none.
        below = bisect.bisect_right(self.starts, value) - 1
        if below >= 0 and self.ends[below] >= value:
            return  # already covered
        above = below + 1
        joins_below = below >= 0 and self.ends[below] + 1 == value
        joins_above = above < len(self.starts) and self.starts[above] == value + 1
        if joins_below and joins_above:
            self.ends[below] = self.ends[above]
            del self.starts[above]
            del self.ends[above]
        elif joins_below:
            self.ends[below] = value
        elif joins_above:
            self.starts[above] = value
        else:
            self.starts.insert(above, value)
            self.ends.insert(above, value)

    def get_intervals(self) -> list[list[int]]:
        return [[start, end] for start, end in zip(self.starts, self.ends)]
