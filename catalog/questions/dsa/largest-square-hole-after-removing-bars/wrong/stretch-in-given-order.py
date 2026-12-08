def largest_square_hole(n: int, m: int, h_bars: list[int], v_bars: list[int]) -> int:
    # Wrong on purpose: measures stretches in the order the bars were given, without sorting them.
    def longest_run(bars: list[int]) -> int:
        best = run = 1
        for previous, current in zip(bars, bars[1:]):
            run = run + 1 if current == previous + 1 else 1
            best = max(best, run)
        return best

    side = min(longest_run(h_bars), longest_run(v_bars)) + 1
    return side * side
