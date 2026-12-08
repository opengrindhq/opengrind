def can_be_valid(s: str, locked: str) -> bool:
    if len(s) % 2:
        return False
    low = high = 0
    for bracket, lock in zip(s, locked):
        if lock == "1":
            step = 1 if bracket == "(" else -1
            low += step
            high += step
        else:
            # A free bracket can close (-1) or open (+1).
            low -= 1
            high += 1
        if high < 0:
            return False
        # Counts below zero are not reachable, so the lowest usable count is zero.
        low = max(low, 0)
    return low == 0
