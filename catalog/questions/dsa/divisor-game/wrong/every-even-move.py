def divisor_game(n: int) -> bool:
    return any(n % x == 0 and (n - x) % 2 == 0 for x in range(1, n))
