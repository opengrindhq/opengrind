def largest_square_hole(n: int, m: int, h_bars: list[int], v_bars: list[int]) -> int:
    def longest_run(bars: list[int]) -> int:
        values = sorted(bars)
        best = run = 1
        for previous, current in zip(values, values[1:]):
            run = run + 1 if current == previous + 1 else 1
            best = max(best, run)
        return best

    side = min(longest_run(h_bars), longest_run(v_bars)) + 1
    return side * side
