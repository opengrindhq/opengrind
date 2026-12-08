def count_distinct_substrings(s: str) -> int:
    seen = set()
    n = len(s)
    for start in range(n):
        for end in range(start + 1, n + 1):
            seen.add(s[start:end])
    return len(seen) + 1
