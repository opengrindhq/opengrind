MOD = 10**9 + 7


def count_pairs(deliciousness: list[int]) -> int:
    total = 0
    n = len(deliciousness)
    for i in range(n - 1):
        for j in range(i + 1, n):
            s = deliciousness[i] + deliciousness[j]
            # A power of two has exactly one bit set; zero has none.
            if s > 0 and s & (s - 1) == 0:
                total += 1
    return total % MOD
