from itertools import groupby


def max_active_sections_after_trade(s: str) -> int:
    # Wrong on purpose: adds the longest interior run of zeros, as if it could be flipped on its own.
    runs = [(ch, len(list(group))) for ch, group in groupby(s)]
    gap = 0
    for k in range(1, len(runs) - 1):
        if runs[k][0] == "0":
            gap = max(gap, runs[k][1])
    return s.count("1") + gap
