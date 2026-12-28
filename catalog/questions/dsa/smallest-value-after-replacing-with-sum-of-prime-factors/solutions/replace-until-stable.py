def smallest_value(n: int) -> int:
    while True:
        m = n
        d = 2
        total = 0
        while d * d <= m:
            while m % d == 0:
                m //= d
                total += d
            d += 1
        if m > 1:
            total += m
        if total == n:
            return n
        n = total
