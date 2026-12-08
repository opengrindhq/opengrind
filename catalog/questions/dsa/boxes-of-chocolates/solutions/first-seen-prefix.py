def max_equal_share(boxes: list[int], k: int) -> int:
    first = {0: 0}
    total = 0
    best = -1
    for x in boxes:
        total += x
        r = total % k
        if r in first:
            best = max(best, total - first[r])
        else:
            first[r] = total
    return best // k if best >= 0 else -1
