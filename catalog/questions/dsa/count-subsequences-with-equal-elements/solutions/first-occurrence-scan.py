def count_equal_subsequences(arr: list[int]) -> int:
    MOD = 10**9 + 7
    total = 0
    for i, x in enumerate(arr):
        if any(arr[j] == x for j in range(i)):
            continue
        c = sum(1 for y in arr if y == x)
        total = (total + pow(2, c, MOD) - 1) % MOD
    return total
