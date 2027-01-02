def equal_split_cuts(text: str) -> list[int]:
    n = len(text)
    half_a = text.count('a') // 2
    half_b = text.count('b') // 2
    first_at = {}  # (a so far, b so far) -> the cut with these counts
    best = None
    pa = pb = 0
    for j in range(n + 1):
        if j > 0:
            if text[j - 1] == 'a':
                pa += 1
            else:
                pb += 1
        # Alice's piece ends at j, so these letters must come before her first cut.
        need_a = pa - half_a
        need_b = pb - half_b
        i = first_at.get((need_a, need_b))
        if i is not None:
            if best is None or (i, j) < best:
                best = (i, j)
        first_at.setdefault((pa, pb), j)
    return list(best)
