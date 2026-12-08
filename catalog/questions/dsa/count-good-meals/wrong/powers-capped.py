MOD = 10**9 + 7


def count_pairs(deliciousness: list[int]) -> int:
    # Wrong on purpose: stops at 2^20, forgetting that two dishes at the top score sum to 2^21.
    powers = [1 << k for k in range(21)]
    seen = {}
    total = 0
    for value in deliciousness:
        for p in powers:
            total += seen.get(p - value, 0)
        seen[value] = seen.get(value, 0) + 1
    return total % MOD
