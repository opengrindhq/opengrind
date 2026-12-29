def count_reachable(s: str, k: int) -> int:
    MOD = 10**9 + 7
    windows = len(s) - k + 1
    # The same as Python's built-in pow(2, windows, MOD), written out.
    base, result, left = 2, 1, windows
    while left > 0:
        if left % 2 == 1:
            result = result * base % MOD
        base = base * base % MOD
        left //= 2
    return result
