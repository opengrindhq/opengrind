def min_distance(word1: str, word2: str) -> int:
    n, m = len(word1), len(word2)
    # steps[i][j]: deletions needed to make word1[i:] and word2[j:] equal.
    steps = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n, -1, -1):
        for j in range(m, -1, -1):
            if i == n:
                steps[i][j] = m - j
            elif j == m:
                steps[i][j] = n - i
            elif word1[i] == word2[j]:
                steps[i][j] = steps[i + 1][j + 1]
            else:
                # One step: delete word1[i] (the cell below) or word2[j] (the cell to the right).
                drop1, drop2 = steps[i + 1][j], steps[i][j + 1]
                steps[i][j] = 1 + min(drop1, drop2)
    return steps[0][0]
