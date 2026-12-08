MOD = 10 ** 9 + 7


def monkey_move(n: int) -> int:
    total = pow(2, n, MOD)
    return (total - 2) % MOD
