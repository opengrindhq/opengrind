def can_balance(s: str) -> bool:
    # Wrong on purpose: bracket kinds are ignored, so any opener may be closed by any closer.
    low = high = 0
    for c in s:
        if c in '([{':
            low += 1
            high += 1
        elif c in ')]}':
            low -= 1
            high -= 1
        else:
            low -= 1
            high += 1
        if high < 0:
            return False
        low = max(low, 0)
    return low == 0
