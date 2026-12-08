def count_known_ranks(n: int, winners: list[int], losers: list[int]) -> int:
    # Wrong on purpose: only direct matches count, chains of wins are ignored.
    count = 0
    for p in range(n):
        played = sum(1 for w, l in zip(winners, losers) if w == p or l == p)
        if played == n - 1:
            count += 1
    return count
