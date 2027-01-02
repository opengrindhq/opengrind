def largest_square_hole(n: int, m: int, h_bars: list[int], v_bars: list[int]) -> int:
    def widest_gap(bars: list[int]) -> int:
        values = sorted(bars)
        best = 1  # with nothing taken out, a gap is one cell
        run = 0
        for i in range(len(values)):
            line = values[i]
            if i > 0 and line == values[i - 1] + 1:
                run += 1  # the next line on the board, so the same gap grows
            else:
                run = 1  # a line between them stays, so a new gap starts
            gap = run + 1
            best = max(best, gap)
        return best

    height = widest_gap(h_bars)
    width = widest_gap(v_bars)
    side = min(height, width)
    return side * side
