def min_operations(s: str) -> int:
    # Wrong on purpose: every pair of equal neighbours is counted as one flip.
    return sum(1 for i in range(1, len(s)) if s[i] == s[i - 1])
