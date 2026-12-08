def equal_split_cuts(text: str) -> list[int]:
    # Wrong on purpose: matches only the a letters and forgets the b letters.
    half_a = text.count('a') // 2
    first_at = {}
    best = None
    pa = 0
    for j in range(len(text) + 1):
        if j > 0 and text[j - 1] == 'a':
            pa += 1
        match = first_at.get(pa - half_a)
        if match is not None:
            cand = (match, j)
            if best is None or cand < best:
                best = cand
        first_at.setdefault(pa, j)
    return list(best)
