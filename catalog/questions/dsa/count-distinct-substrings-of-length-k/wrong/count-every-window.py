def count_distinct_substrings(password: str, k: int) -> int:
    # Wrong on purpose: counts every window, forgetting that repeats count once.
    return max(0, len(password) - k + 1)
