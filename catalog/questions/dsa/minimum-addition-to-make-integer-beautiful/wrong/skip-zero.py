def make_integer_beautiful(n: int, target: int) -> int:
    # Wrong on purpose: always adds at least 1, so an already beautiful n never gets the answer 0.
    p = 1
    while True:
        x = p - n % p
        if sum(map(int, str(n + x))) <= target:
            return x
        p *= 10
