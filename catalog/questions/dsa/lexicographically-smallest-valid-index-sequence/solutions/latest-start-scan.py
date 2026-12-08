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
    j = 0
    changed = False
    for i in range(n):
        if j == m:
            break
        if word1[i] == word2[j]:
            seq.append(i)
            j += 1
        elif not changed and latest[j + 1] > i:
            seq.append(i)
            j += 1
            changed = True
    return seq if j == m else []
