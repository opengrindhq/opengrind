def prefix_count(words: list[str], pref: str) -> int:
    m = len(pref)
    count = 0
    for i in range(len(words)):
        w = words[i]
        # A word shorter than pref gives all its letters, which can never equal pref.
        lead = w[:m]
        if lead == pref:
            count += 1
    return count
