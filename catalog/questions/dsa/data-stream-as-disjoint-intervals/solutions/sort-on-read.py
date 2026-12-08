class SummaryRanges:
    def __init__(self):
        self.values = []

    def add_num(self, value: int) -> None:
        self.values.append(value)

    def get_intervals(self) -> list[list[int]]:
        ranges = []
        for value in sorted(set(self.values)):
            if ranges and ranges[-1][1] + 1 == value:
                ranges[-1][1] = value
            else:
                ranges.append([value, value])
        return ranges
