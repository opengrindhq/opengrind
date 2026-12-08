import bisect


class SummaryRanges:
    def __init__(self):
        self.starts = []  # sorted: the first number of each range
        self.ends = []    # the last number of each range, in the same order

    def add_num(self, value: int) -> None:
        # The last range that starts at or before value, or -1 if there is none.
        i = bisect.bisect_right(self.starts, value) - 1
        if i >= 0 and self.ends[i] >= value:
            return  # already covered
        joins_left = i >= 0 and self.ends[i] + 1 == value
        joins_right = i + 1 < len(self.starts) and self.starts[i + 1] == value + 1
        if joins_left and joins_right:
            self.ends[i] = self.ends[i + 1]
            del self.starts[i + 1]
            del self.ends[i + 1]
        elif joins_left:
            self.ends[i] = value
        elif joins_right:
            self.starts[i + 1] = value
        else:
            self.starts.insert(i + 1, value)
            self.ends.insert(i + 1, value)

    def get_intervals(self) -> list[list[int]]:
        return [[s, e] for s, e in zip(self.starts, self.ends)]
