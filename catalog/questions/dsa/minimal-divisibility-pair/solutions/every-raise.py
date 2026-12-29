def min_divisible_sum(a: int, b: int) -> int:
    best = None
    for new_a in range(a, max(a, b) + 1):
        copies = (b - 1) // new_a + 1
        reach = copies * new_a
        x = new_a - a
        y = reach - b
        total = x + y
        if best is None or total < best:
            best = total
    return best
