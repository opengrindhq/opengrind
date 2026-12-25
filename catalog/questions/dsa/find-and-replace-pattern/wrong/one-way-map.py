def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    # Wrong on purpose: checks that each pattern letter keeps one partner, but not that two letters never share one.
    out = []
    for word in words:
        forward = {}
        ok = True
        for i in range(len(pattern)):
            p, c = pattern[i], word[i]
            if p not in forward:
                forward[p] = c
            if forward[p] != c:
                ok = False
                break
        if ok:
            out.append(word)
    return out
