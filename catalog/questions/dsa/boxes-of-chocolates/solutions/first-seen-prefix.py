def max_equal_share(boxes: list[int], k: int) -> int:
    first = {0: 0}  # leftover -> the first running total that left it
    total = 0
    best = -1  # the largest total of a run that divides evenly
    for x in boxes:
        total += x
        leftover = total % k
        before = first.get(leftover, -1)
        if before >= 0:
            held = total - before  # what the run between the two totals holds
            best = max(best, held)
        else:
            first[leftover] = total
    return best // k if best >= 0 else -1
