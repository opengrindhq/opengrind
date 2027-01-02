import re


def max_active_sections_after_trade(s: str) -> int:
    n = len(s)
    best = s.count("1")
    # Runs of 1s with a 0 on both sides: [start, end).
    blocks = [run.span() for run in re.finditer("1+", s) if run.start() > 0 and run.end() < n]
    for start, end in blocks:
        off = s[:start] + "0" * (end - start) + s[end:]
        # The longest run of 0s is the best one to fill.
        zeros = [run.span() for run in re.finditer("0+", off)]
        gap_start, gap_end = max(zeros, key=lambda span: span[1] - span[0])
        filled = gap_end - gap_start
        on = off[:gap_start] + "1" * filled + off[gap_end:]
        count = on.count("1")
        best = max(best, count)
    return best
