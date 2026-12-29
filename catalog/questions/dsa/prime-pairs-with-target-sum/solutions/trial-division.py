def find_prime_pairs(n: int) -> list[list[int]]:
    def smallest_divisor(v: int) -> int:
        """The first number from 2 up that divides v. A prime has only itself."""
        if v < 2:
            return 0  # 1 is not prime
        d = 2
        while d * d <= v:
            if v % d == 0:
                return d
            d += 1
        return v

    pairs = []
    for x in range(1, n // 2 + 1):
        y = n - x
        x_divisor = smallest_divisor(x)
        if x_divisor == x:
            y_divisor = smallest_divisor(y)
            if y_divisor == y:
                pairs.append([x, y])
    return pairs
