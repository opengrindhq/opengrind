def prefix_count(words: list[str], pref: str) -> int:
    # Wrong on purpose: only the first letter of the prefix is compared with each word.
    return sum(1 for w in words if w[0] == pref[0])
