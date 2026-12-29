def make_integer_beautiful(n: int, target: int) -> int:
    p = 1
    while True:
        # Smallest multiple of p that is at least n. When p is 1, that is n itself.
        m = (n + p - 1) // p * p
        digits = str(m)
        digit_sum = sum(map(int, digits))
        if digit_sum <= target:
            return m - n
        # Every number skipped on the way to the next m has a digit sum at least this big.
        p *= 10
