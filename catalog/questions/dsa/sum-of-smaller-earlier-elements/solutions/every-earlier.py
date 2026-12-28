def sum_smaller_earlier(resistance: list[int]) -> list[int]:
    MOD = 1_000_000_007
    result = []
    for i, x in enumerate(resistance):
        total = 0
        for j in range(i):
            if resistance[j] < x:
                total += resistance[j]
        result.append(total % MOD)
    return result
