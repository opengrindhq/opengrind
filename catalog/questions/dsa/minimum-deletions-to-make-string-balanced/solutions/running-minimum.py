def minimum_deletions(s: str) -> int:
    deletions = 0
    b_seen = 0
    for ch in s:
        if ch == "b":
            b_seen += 1
        else:
            # Either delete this a, or keep it, which means deleting every b before it.
            deletions = min(deletions + 1, b_seen)
    return deletions
