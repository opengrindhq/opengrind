def prefix_count(words: list[str], pref: str) -> int:
    # Wrong on purpose: the prefix is searched for anywhere inside each word.
    m = len(pref)
    count = 0
    for i in range(len(words)):
        w = words[i]
        at = w.find(pref)
        if at >= 0:
            count += 1
    return count
