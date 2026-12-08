def max_score(s: str) -> int:
    # Wrong on purpose: lets either part be empty.
    return max(s[:k].count("0") + s[k:].count("1") for k in range(len(s) + 1))
