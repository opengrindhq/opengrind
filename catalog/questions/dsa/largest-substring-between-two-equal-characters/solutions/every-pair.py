def max_length_between_equal_characters(s: str) -> int:
    best = -1
    for i in range(len(s)):
        for j in range(i + 1, len(s)):
            if s[i] == s[j]:
                gap = j - i - 1
                best = max(best, gap)
    return best
