def find_prime_pairs(n: int) -> list[list[int]]:
    def is_prime(v: int) -> bool:
        if v < 2:
            return False
        d = 2
        while d * d <= v:
            if v % d == 0:
                return False
            d += 1
        return True

    return [[x, n - x] for x in range(1, n // 2 + 1) if is_prime(x) and is_prime(n - x)]
