def count_equal_subsequences(arr: list[int]) -> int:
    MOD = 10**9 + 7
    counts: dict[int, int] = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    total = 0
    for c in counts.values():
        power = 1
        for _ in range(c):
            power = power * 2 % MOD
        added = power - 1
        total = (total + added) % MOD
    return total
