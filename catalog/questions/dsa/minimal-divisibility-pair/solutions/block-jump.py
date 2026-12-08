def min_divisible_sum(a: int, b: int) -> int:
    top = max(a, b)
    best = None
    s = a
    while s <= top:
        t = (b - 1) // s
        end = top if t == 0 else min(top, (b - 1) // t)
        y = (t + 1) * s - b
        total = (s - a) + y
        if best is None or total < best:
            best = total
        s = end + 1
    return best
