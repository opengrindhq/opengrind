def min_moves(arr: list[int]) -> int:
    n = len(arr)
    INF = 10 ** 9
    # fewest[i][j]: the fewest moves that clear places i to j. An empty stretch has i = j + 1, and stays 0.
    fewest = [[0] * n for _ in range(n + 1)]
    # inside[i][j]: moves made between i and j, so that what stays there is a palindrome or nothing.
    inside = [[0] * n for _ in range(n)]
    # kept[i][j]: place i stays, alone or with a mate. Moves that take out the others before j.
    kept = [[INF] * n for _ in range(n)]
    # together[i][j]: moves that clear i to j when i and j leave in the same move.
    together = [[INF] * n for _ in range(n)]
    for length in range(1, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            if i < j:
                best = fewest[i + 1][j - 1]  # nothing stays between them
                for stay in range(i + 1, j):  # the first value that stays
                    best = min(best, fewest[i + 1][stay - 1] + kept[stay][j])
                inside[i][j] = best
            best = INF
            for mate in range(i, j):  # mate == i: it stays alone, in the centre
                if arr[mate] == arr[i]:
                    best = min(best, inside[i][mate] + fewest[mate + 1][j - 1])
            kept[i][j] = best
            if i == j:
                together[i][j] = 1
            elif arr[i] == arr[j]:
                together[i][j] = 1 + inside[i][j]
            best = INF
            for last in range(i, j + 1):  # the last value in the first value's move
                best = min(best, together[i][last] + fewest[last + 1][j])
            fewest[i][j] = best
    return fewest[0][n - 1]
