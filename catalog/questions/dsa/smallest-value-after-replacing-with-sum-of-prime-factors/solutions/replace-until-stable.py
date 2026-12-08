def smallest_value(n: int) -> int:
    while True:
        total = 0
        m = n
        d = 2
        while d * d <= m:
            while m % d == 0:
                total += d
                m //= d
            d += 1
        if m > 1:
            total += m
        if total == n:
            return n
        n = total
