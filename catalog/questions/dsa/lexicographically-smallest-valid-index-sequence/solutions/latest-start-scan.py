def smallest_valid_indices(word1: str, word2: str) -> list[int]:
    n, m = len(word1), len(word2)
    # latest[j]: the furthest-right index word2[j] can take so that word2[j:] still matches exactly; -1 if none.
    latest = [-1] * (m + 1)
    latest[m] = n
    pos = n
    for j in range(m - 1, -1, -1):
        pos -= 1
        while pos >= 0 and word1[pos] != word2[j]:
            pos -= 1
        if pos < 0:
            break
        latest[j] = pos
    seq = []
    placed = 0
    changed = False
    for i in range(n):
        if placed == m:
            break
        need = word2[placed]
        # rest: the latest index where the letters after word2[placed] can start.
        rest = latest[placed + 1]
        if word1[i] == need:
            seq.append(i)
            placed += 1
        elif not changed and rest > i:
            seq.append(i)
            placed += 1
            changed = True
    return seq if placed == m else []
