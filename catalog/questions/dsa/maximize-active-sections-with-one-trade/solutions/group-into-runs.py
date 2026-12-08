from itertools import groupby


def max_active_sections_after_trade(s: str) -> int:
    runs = [(ch, len(list(group))) for ch, group in groupby(s)]
    best = 0
    for k in range(1, len(runs) - 1):
        if runs[k][0] == "1":
            best = max(best, runs[k - 1][1] + runs[k + 1][1])
    return s.count("1") + best
