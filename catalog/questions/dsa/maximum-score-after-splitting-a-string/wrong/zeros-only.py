def max_score(s: str) -> int:
    # Wrong on purpose: counts only the zeros on the left and ignores the ones on the right.
    return max(s[:k].count("0") for k in range(1, len(s)))
