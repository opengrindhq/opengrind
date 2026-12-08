def make_integer_beautiful(n: int, target: int) -> int:
    p = 1
    while True:
        # Smallest multiple of p that is at least n.
        m = (n + p - 1) // p * p
        if sum(map(int, str(m))) <= target:
            return m - n
        p *= 10
