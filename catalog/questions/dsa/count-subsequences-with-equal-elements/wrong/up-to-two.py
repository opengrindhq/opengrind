def count_equal_subsequences(arr: list[int]) -> int:
    # Wrong on purpose: only counts subsequences of length one or two.
    MOD = 10**9 + 7
    counts: dict[int, int] = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    total = 0
    for c in counts.values():
        total = (total + c * (c + 1) // 2) % MOD
    return total
