def count_equal_subsequences(arr: list[int]) -> int:
    # Wrong on purpose: counts each element as one subsequence and ignores repeated values.
    return len(arr) % (10**9 + 7)
