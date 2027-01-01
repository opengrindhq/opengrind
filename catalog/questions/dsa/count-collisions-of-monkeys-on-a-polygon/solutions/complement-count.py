MOD = 10 ** 9 + 7


def monkey_move(n: int) -> int:
    # The same as Python's built-in pow(2, n, MOD), written out.
    total = 1
    ways = 2
    blocks = n
    while blocks > 0:
        if blocks % 2 == 1:
            product = total * ways
            total = product % MOD
        ways = ways * ways % MOD
        blocks //= 2
    return (total - 2) % MOD
