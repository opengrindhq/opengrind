def max_consecutive_ones(s: str, k: int) -> int:
    best = 0
    for start in range(len(s) - k + 1):
        edited = s[:start] + '1' * k + s[start + k:]
        longest = 0
        ones = 0
        for c in edited:
            ones = ones + 1 if c == '1' else 0
            longest = max(longest, ones)
        best = max(best, longest)
    return best
