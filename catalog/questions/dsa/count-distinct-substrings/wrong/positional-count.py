def count_distinct_substrings(s: str) -> int:
    # Wrong on purpose: counts every substring by its place, so repeated text is counted again.
    n = len(s)
    return n * (n + 1) // 2 + 1
