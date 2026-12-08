def equal_split_cuts(text: str) -> list[int]:
    n = len(text)
    half_a = text.count('a') // 2
    half_b = text.count('b') // 2
    first_at = {}
    best = None
    pa = pb = 0
    for j in range(n + 1):
        if j > 0:
            if text[j - 1] == 'a':
                pa += 1
            else:
                pb += 1
        match = first_at.get((pa - half_a, pb - half_b))
        if match is not None:
            cand = (match, j)
            if best is None or cand < best:
                best = cand
        first_at.setdefault((pa, pb), j)
    return list(best)
