def min_distinguishing_columns(strings: list[str]) -> int:
    # Wrong on purpose: keep each position in order if it tells apart a pair that is still untold.
    n = len(strings)
    untold = {(i, j) for i in range(n) for j in range(i + 1, n)}
    kept = 0
    for c in range(len(strings[0])):
        newly = {(i, j) for (i, j) in untold if strings[i][c] != strings[j][c]}
        if newly:
            kept += 1
            untold -= newly
    return kept
