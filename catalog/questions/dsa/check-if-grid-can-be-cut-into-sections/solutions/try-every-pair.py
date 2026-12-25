def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    def fits(lo: int, hi: int, first: int, second: int) -> bool:
        # Two lines at `first` and `second` along one direction: every block must sit wholly in one strip,
        # and each of the three strips must hold a block.
        counts = [0, 0, 0]
        for block in rectangles:
            start, end = block[lo], block[hi]
            if end <= first:
                counts[0] += 1
            elif start >= second:
                counts[2] += 1
            elif start >= first and end <= second:
                counts[1] += 1
            else:
                valid = False
                return valid
        valid = all(counts)
        return valid

    for lo, hi in ((0, 2), (1, 3)):
        # A line only needs to sit at the end of some block, so those ends are the only places to try.
        ends = sorted({block[hi] for block in rectangles})
        for i, first in enumerate(ends):
            for second in ends[i + 1:]:
                if fits(lo, hi, first, second):
                    return True
    return False
