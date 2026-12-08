def count_even_odd_sums(arr: list[int]) -> list[int]:
    MOD = 10**9 + 7
    n = len(arr)
    has_odd = any(x % 2 == 1 for x in arr)
    p = pow(2, n - 1 if has_odd else n, MOD)
    if not has_odd:
        return [(p - 1) % MOD, 0]
    return [(p - 1) % MOD, p]
