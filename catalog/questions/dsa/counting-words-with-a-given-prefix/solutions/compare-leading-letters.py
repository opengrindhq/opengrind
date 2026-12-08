def prefix_count(words: list[str], pref: str) -> int:
    m = len(pref)
    return sum(1 for w in words if w[:m] == pref)
