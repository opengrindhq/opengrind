def smallest_value(n: int) -> int:
    # Wrong on purpose: adds each distinct prime factor once, no matter how often it divides n.
    while True:
        total = 0
        m = n
        d = 2
        while d * d <= m:
            if m % d == 0:
                total += d
                while m % d == 0:
                    m //= d
            d += 1
        if m > 1:
            total += m
        if total == n:
            return n
        n = total
