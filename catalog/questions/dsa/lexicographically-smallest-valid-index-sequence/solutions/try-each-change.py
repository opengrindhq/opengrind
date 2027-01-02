def smallest_valid_indices(word1: str, word2: str) -> list[int]:
    n, m = len(word1), len(word2)
    best = []
    for free in range(m):
        # word2[free] may take any letter; every other letter must match exactly.
        picks = []
        for i in range(n):
            j = len(picks)
            if j < m and (j == free or word1[i] == word2[j]):
                picks.append(i)
        if len(picks) == m and (not best or picks < best):
            best = picks
    return best
