def min_divisible_sum(a: int, b: int) -> int:
    top = max(a, b)
    best = None
    new_a = a
    while new_a <= top:
        copies = (b - 1) // new_a + 1
        # the last new a that still needs this many copies
        last = top if copies == 1 else min(top, (b - 1) // (copies - 1))
        reach = copies * new_a
        x = new_a - a
        y = reach - b
        total = x + y
        if best is None or total < best:
            best = total
        new_a = last + 1
    return best
