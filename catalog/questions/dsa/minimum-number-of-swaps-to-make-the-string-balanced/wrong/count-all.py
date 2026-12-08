def min_swaps(s: str) -> int:
    # Wrong on purpose: every unmatched closing bracket is charged a full swap.
    depth = 0
    unmatched = 0
    for c in s:
        if c == "[":
            depth += 1
        elif depth > 0:
            depth -= 1
        else:
            unmatched += 1
    return unmatched
