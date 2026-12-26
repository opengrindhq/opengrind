def nth_magical_number(n: int, a: int, b: int) -> int:
    next_a, next_b = a, b
    last = 0
    for place in range(1, n + 1):
        if next_a < next_b:
            last = next_a
            next_a += a
        elif next_b < next_a:
            last = next_b
            next_b += b
        else:
            # A common multiple is one magical number, so advance both lists.
            last = next_a
            next_a += a
            next_b += b
    return last % (10**9 + 7)
