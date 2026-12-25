def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    out = []
    for word in words:
        forward, backward = {}, {}
        ok = True
        for i in range(len(pattern)):
            p, c = pattern[i], word[i]
            if p not in forward:
                forward[p] = c
            if c not in backward:
                backward[c] = p
            if forward[p] != c or backward[c] != p:
                ok = False
                break
        if ok:
            out.append(word)
    return out
