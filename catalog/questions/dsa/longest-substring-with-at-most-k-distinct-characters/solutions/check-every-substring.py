def longest_substring_at_most_k(s: str, k: int) -> int:
    best = 0
    for start in range(len(s)):
        fits = 0
        for end in range(start, len(s)):
            length = end - start + 1
            distinct = len(set(s[start:end + 1]))
            if distinct <= k:
                fits = length
        best = max(best, fits)
    return best
