def min_swaps(s: str) -> int:
    depth = 0
    unmatched = 0
    for c in s:
        if c == "[":
            depth += 1
        elif depth > 0:
            depth -= 1
        else:
            unmatched += 1
    # One swap can fix two unmatched closing brackets, so the answer is the count halved, rounded up.
    return (unmatched + 1) // 2
