def digit_count(num: str) -> bool:
    # Wrong on purpose: a 0 at a position is taken to need no check.
    counts = [0] * 10
    for ch in num:
        counts[int(ch)] += 1
    for i, ch in enumerate(num):
        if ch == "0":
            continue
        if counts[i] != int(ch):
            return False
    return True
