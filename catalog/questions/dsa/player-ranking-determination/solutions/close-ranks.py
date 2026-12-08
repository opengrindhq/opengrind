def count_known_ranks(n: int, winners: list[int], losers: list[int]) -> int:
    beats = [[False] * n for _ in range(n)]
    for w, l in zip(winners, losers):
        beats[w][l] = True
    for k in range(n):
        for i in range(n):
            if beats[i][k]:
                for j in range(n):
                    if beats[k][j]:
                        beats[i][j] = True
    count = 0
    for p in range(n):
        linked = sum(1 for q in range(n) if q != p and (beats[p][q] or beats[q][p]))
        if linked == n - 1:
            count += 1
    return count
