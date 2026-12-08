MOD = 10**9 + 7


def count_pairs(deliciousness: list[int]) -> int:
    # Wrong on purpose: remembers each score once, so a third dish with a repeated score is undercounted.
    powers = [1 << k for k in range(22)]
    seen = set()
    total = 0
    for value in deliciousness:
        for p in powers:
            if p - value in seen:
                total += 1
        seen.add(value)
    return total % MOD
