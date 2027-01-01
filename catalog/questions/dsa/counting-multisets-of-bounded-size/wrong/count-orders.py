MOD = 10**9 + 7


def count_multisets(n: int, k: int) -> int:
    # Wrong on purpose: n choices for each item counts the same purchase once for every order of picking it.
    total = 0
    ways = 1
    for size in range(1, k + 1):
        ways = ways * n % MOD
        total = (total + ways) % MOD
    return total
