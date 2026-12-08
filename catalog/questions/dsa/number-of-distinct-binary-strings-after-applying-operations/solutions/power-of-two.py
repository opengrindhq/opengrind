def count_reachable(s: str, k: int) -> int:
    return pow(2, len(s) - k + 1, 1000000007)
