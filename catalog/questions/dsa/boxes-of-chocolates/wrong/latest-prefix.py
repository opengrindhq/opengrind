def max_equal_share(boxes: list[int], k: int) -> int:
    # Wrong on purpose: remembers the latest running total for each leftover.
    latest = {0: 0}
    total = 0
    best = -1
    for x in boxes:
        total += x
        r = total % k
        if r in latest:
            best = max(best, total - latest[r])
        latest[r] = total
    return best // k if best >= 0 else -1
