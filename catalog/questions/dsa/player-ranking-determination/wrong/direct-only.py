def count_known_ranks(n: int, winners: list[int], losers: list[int]) -> int:
    # Wrong on purpose: only direct matches count, chains of wins are ignored.
    others = n - 1
    count = 0
    for p in range(n):
        met = [l if w == p else w for w, l in zip(winners, losers) if p in (w, l)]
        played = len(met)
        if played == others:
            count += 1
    return count
