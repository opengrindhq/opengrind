import bisect


class SummaryRanges:
    def __init__(self):
        self.starts = []
        self.ends = []

    def add_num(self, value: int) -> None:
        # Wrong on purpose: a new number can extend the range on its left, but never joins the range on its right.
        i = bisect.bisect_right(self.starts, value) - 1
        if i >= 0 and self.ends[i] >= value:
            return
        if i >= 0 and self.ends[i] + 1 == value:
            self.ends[i] = value
        else:
            self.starts.insert(i + 1, value)
            self.ends.insert(i + 1, value)

    def get_intervals(self) -> list[list[int]]:
        return [[s, e] for s, e in zip(self.starts, self.ends)]
