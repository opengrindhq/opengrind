def alien_order(words: list[str], k: int) -> str:
    pairs = set()
    for a, b in zip(words, words[1:]):
        for x, y in zip(a, b):
            if x != y:
                pairs.add((x, y))
                break
        else:
            if len(a) > len(b):
                return ""
    letters = [chr(97 + i) for i in range(k)]
    out = []
    while len(out) < k:
        free = None
        for c in letters:
            if c not in out and not any(y == c and x not in out for x, y in pairs):
                free = c
                break
        if free is None:
            return ""
        out.append(free)
    return "".join(out)
