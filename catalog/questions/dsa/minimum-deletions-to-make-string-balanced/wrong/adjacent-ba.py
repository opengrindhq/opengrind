def minimum_deletions(s: str) -> int:
    # Wrong on purpose: counts only b's that sit directly before an a.
    return sum(1 for i in range(len(s) - 1) if s[i] == "b" and s[i + 1] == "a")
