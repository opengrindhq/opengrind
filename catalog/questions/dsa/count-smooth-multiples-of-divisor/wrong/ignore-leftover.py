def count_smooth_multiples(n: int, d: int) -> int:
    # Wrong on purpose: strips 2, 3 and 5 from d and never checks what is left over.
    counts = []
    for p in (2, 3, 5):
        e = 0
        while d % p == 0:
            d //= p
            e += 1
        counts.append(e)
    a, b, c = counts
    total = 0
    p2 = 2 ** a
    while p2 <= n:
        p3 = p2 * 3 ** b
        while p3 <= n:
            p5 = p3 * 5 ** c
            while p5 <= n:
                total += 1
                p5 *= 5
            p3 *= 3
        p2 *= 2
    return total
