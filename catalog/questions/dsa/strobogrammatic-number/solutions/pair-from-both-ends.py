def is_strobogrammatic(num: str) -> bool:
    turn = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    lo, hi = 0, len(num) - 1
    while lo <= hi:
        digit, opposite = num[lo], num[hi]
        partner = turn.get(digit)  # None when the digit can't be turned
        if partner != opposite:
            return False
        lo += 1
        hi -= 1
    return True
