def check_ones_segment(s: str) -> bool:
    # Wrong on purpose: counts the zeros instead of looking at what comes after them.
    zeros = 0
    for c in s:
        if c == "0":
            zeros += 1
    return zeros <= 1
