def prefix_count(words: list[str], pref: str) -> int:
    # Wrong on purpose: the prefix is searched for anywhere inside each word.
    return sum(1 for w in words if pref in w)
