def min_swaps(s: str) -> int:
    # Wrong on purpose: the count is halved with rounding down, so an odd leftover closer costs nothing.
    depth = 0
    unmatched = 0
    for c in s:
        if c == "[":
            depth += 1
        elif depth > 0:
            depth -= 1
        else:
            unmatched += 1
    return unmatched // 2
