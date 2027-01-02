def largest_square_hole(n: int, m: int, h_bars: list[int], v_bars: list[int]) -> int:
    def widest_gap(bars: list[int]) -> int:
        best = 1  # with nothing taken out, a gap is one cell
        for first in bars:
            last = first
            while last + 1 in bars:  # reads the whole list to find the next line
                last += 1
            gap = last - first + 2  # from line first - 1 to line last + 1
            best = max(best, gap)
        return best

    height = widest_gap(h_bars)
    width = widest_gap(v_bars)
    side = min(height, width)
    return side * side
