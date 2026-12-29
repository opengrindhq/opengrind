def count_known_ranks(n: int, winners: list[int], losers: list[int]) -> int:
    others = n - 1
    beats = [[False] * n for _ in range(n)]
    for w, l in zip(winners, losers):
        beats[w][l] = True
    # Each player takes a turn as the middle of a chain: everyone who beats mid also beats everyone mid beats.
    for mid in range(n):
        beat_mid = [i for i in range(n) if beats[i][mid]]
        mid_beats = [j for j in range(n) if beats[mid][j]]
        for i in beat_mid:
            for j in mid_beats:
                beats[i][j] = True
    count = 0
    for p in range(n):
        ahead = [q for q in range(n) if beats[q][p]]
        behind = [q for q in range(n) if beats[p][q]]
        linked = len(ahead) + len(behind)
        if linked == others:
            count += 1
    return count
