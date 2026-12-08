MOD = 10**9 + 7


def count_pairs(deliciousness: list[int]) -> int:
    # Two scores sum to at most 2^20 + 2^20 = 2^21, so only the powers 1 up to 2^21 can ever be a sum.
    powers = [1 << k for k in range(22)]
    seen = {}
    total = 0
    for value in deliciousness:
        # For each power, the earlier dishes that complete it are the ones scored power - value.
        for p in powers:
            total += seen.get(p - value, 0)
        seen[value] = seen.get(value, 0) + 1
    return total % MOD
