def digit_count(num: str) -> bool:
    # Wrong on purpose: a 0 at a position is taken to need no check.
    counts = [0] * 10
    for ch in num:
        counts[int(ch)] += 1
    for i in range(len(num)):
        need = int(num[i])
        count = counts[i]
        if need == 0:
            continue
        if count != need:
            return False
    return True
