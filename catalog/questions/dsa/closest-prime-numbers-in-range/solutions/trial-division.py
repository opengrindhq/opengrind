def closest_primes(left: int, right: int) -> list[int]:
    def is_prime(n: int) -> bool:
        if n < 2:
            return False
        d = 2
        while d * d <= n:
            remainder = n % d
            if remainder == 0:
                return False
            d += 1
        return True

    best = [-1, -1]
    best_gap = None
    previous = None
    for number in range(left, right + 1):
        if not is_prime(number):
            continue
        if previous is not None:
            gap = number - previous
            if best_gap is None or gap < best_gap:
                best_gap = gap
                best = [previous, number]
        previous = number
    return best
