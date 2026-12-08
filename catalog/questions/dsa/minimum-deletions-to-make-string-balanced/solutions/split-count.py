def minimum_deletions(s: str) -> int:
    # Every balanced string is some a's followed by some b's, so try every cut and recount each side.
    return min(s[:k].count("b") + s[k:].count("a") for k in range(len(s) + 1))
