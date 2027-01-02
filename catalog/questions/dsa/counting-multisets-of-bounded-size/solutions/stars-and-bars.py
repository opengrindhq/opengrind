MOD = 10**9 + 7


def count_multisets(n: int, k: int) -> int:
    num = 1
    den = 1
    for i in range(1, k + 1):
        places = n + i
        num = num * places % MOD
        den = den * i % MOD
    total = num * pow(den, MOD - 2, MOD) % MOD
    return (total - 1) % MOD
