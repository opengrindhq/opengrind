def sum_smaller_earlier(resistance: list[int]) -> list[int]:
    # Wrong on purpose: also adds earlier buildings with the same resistance.
    MOD = 1000000007
    result = []
    for i, x in enumerate(resistance):
        total = 0
        for j in range(i):
            if resistance[j] <= x:
                total += resistance[j]
        result.append(total % MOD)
    return result
