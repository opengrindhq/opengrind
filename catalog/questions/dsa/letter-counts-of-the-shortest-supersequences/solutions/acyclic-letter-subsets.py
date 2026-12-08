def shortest_supersequence_counts(words: list[str]) -> list[list[int]]:
    letters = sorted(set("".join(words)))
    index = {c: i for i, c in enumerate(letters)}
    m = len(letters)
    forced = 0  # letters with a word like aa: they must appear twice
    into = [0] * m  # into[v] marks the letters u with a word uv, u != v
    for w in words:
        a, b = index[w[0]], index[w[1]]
        if a == b:
            forced |= 1 << a
        else:
            into[b] |= 1 << a
    # good[mask]: the letters in mask, used once each, have no loop among their words.
    good = [False] * (1 << m)
    good[0] = True
    for mask in range(1, 1 << m):
        if mask & forced:
            continue
        for v in range(m):
            if (mask >> v) & 1 and (into[v] & mask) == 0 and good[mask ^ (1 << v)]:
                good[mask] = True
                break
    most = max(bin(mask).count("1") for mask in range(1 << m) if good[mask])
    out = []
    for mask in range(1 << m):
        if good[mask] and bin(mask).count("1") == most:
            vec = [0] * 26
            for c, i in index.items():
                vec[ord(c) - ord("a")] = 1 if (mask >> i) & 1 else 2
            out.append(vec)
    return out
