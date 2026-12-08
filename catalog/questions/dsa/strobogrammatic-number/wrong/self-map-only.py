def is_strobogrammatic(num: str) -> bool:
    # Wrong on purpose: treats 6 and 9 as turning into themselves.
    turn = {"0": "0", "1": "1", "6": "6", "8": "8", "9": "9"}
    lo, hi = 0, len(num) - 1
    while lo <= hi:
        if turn.get(num[lo]) != num[hi]:
            return False
        lo += 1
        hi -= 1
    return True
