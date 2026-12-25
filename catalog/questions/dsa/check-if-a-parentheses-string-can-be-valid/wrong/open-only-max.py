def can_be_valid(s: str, locked: str) -> bool:
    # Wrong on purpose: tracks only the most brackets that can be open.
    high = 0
    for bracket, lock in zip(s, locked):
        if lock == "1":
            high += 1 if bracket == "(" else -1
        else:
            high += 1
        if high < 0:
            return False
    return high == 0
