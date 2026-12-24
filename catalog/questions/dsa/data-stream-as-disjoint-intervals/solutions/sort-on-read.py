class SummaryRanges:
    def __init__(self):
        self.values = []  # every number, in the order it arrived

    def add_num(self, value: int) -> None:
        self.values.append(value)

    def get_intervals(self) -> list[list[int]]:
        numbers = sorted(set(self.values))
        ranges = []
        for value in numbers:
            if ranges and ranges[-1][1] + 1 == value:
                ranges[-1][1] = value
            else:
                ranges.append([value, value])
        return ranges
