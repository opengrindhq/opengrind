MOD = 10**9 + 7


def count_pairs(deliciousness: list[int]) -> int:
    # Two scores sum to at most 2^20 + 2^20 = 2^21, so only the powers 1 up to 2^21 can ever be a sum.
    powers = [1 << k for k in range(22)]
    seen = {}  # score -> how many earlier dishes have it
    total = 0
    for value in deliciousness:
        # For each power, the earlier dishes that complete it are the ones scored power - value.
        partners = [p - value for p in powers]
        matches = [seen.get(partner, 0) for partner in partners]
        found = sum(matches)
        total += found
        seen[value] = seen.get(value, 0) + 1
    return total % MOD
