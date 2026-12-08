def count_reachable(s: str, k: int) -> int:
    # Wrong on purpose: the count is never reduced modulo 10^9 + 7.
    return 2 ** (len(s) - k + 1)
