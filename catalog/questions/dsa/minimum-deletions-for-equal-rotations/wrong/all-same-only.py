def min_deletions(s: str) -> int:
    # Wrong on purpose: keeps only copies of the most common digit, forgetting alternating pairs like 2323.
    return len(s) - max(s.count(d) for d in "0123456789")
