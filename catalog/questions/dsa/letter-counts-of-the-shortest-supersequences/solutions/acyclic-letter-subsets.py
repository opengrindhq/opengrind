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
        first, rest = -1, mask
        for v in range(m):
            if (mask >> v) & 1 and (into[v] & mask) == 0:
                # No arrow into v from the others, so v can go first.
                first, rest = v, mask ^ (1 << v)
                break
        fits = first != -1 and good[rest]
        good[mask] = fits
    most = max(bin(mask).count("1") for mask in range(1 << m) if good[mask])
    best = [s for s in range(1 << m) if good[s] and bin(s).count("1") == most]
    out = []
    for once in best:
        vec = [0] * 26
        for c, i in index.items():
            vec[ord(c) - ord("a")] = 1 if (once >> i) & 1 else 2
        out.append(vec)
    return out
