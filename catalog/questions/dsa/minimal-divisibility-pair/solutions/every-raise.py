def min_divisible_sum(a: int, b: int) -> int:
    best = None
    for new_a in range(a, max(a, b) + 1):
        y = ((b - 1) // new_a + 1) * new_a - b
        total = (new_a - a) + y
        if best is None or total < best:
            best = total
    return best
