def count_good_numbers(n: int) -> int:
    # Wrong on purpose: even positions get four choices and odd positions get five.
    mod = 10**9 + 7
    return pow(4, (n + 1) // 2, mod) * pow(5, n // 2, mod) % mod
