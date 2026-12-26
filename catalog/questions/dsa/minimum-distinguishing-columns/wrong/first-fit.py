def min_distinguishing_columns(strings: list[str]) -> int:
    # Wrong on purpose: go through the positions in order and keep each one that tells apart a pair still tied.
    n = len(strings)
    tied = {(i, j) for i in range(n) for j in range(i + 1, n)}
    kept = 0
    for c in range(len(strings[0])):
        newly = {(i, j) for (i, j) in tied if strings[i][c] != strings[j][c]}
        if newly:
            kept += 1
            tied -= newly
    return kept
