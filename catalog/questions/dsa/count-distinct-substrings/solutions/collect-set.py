def count_distinct_substrings(s: str) -> int:
    seen = set()
    n = len(s)
    for start in range(n):
        for end in range(start + 1, n + 1):
            text = s[start:end]
            seen.add(text)
    return len(seen) + 1  # the empty substring
