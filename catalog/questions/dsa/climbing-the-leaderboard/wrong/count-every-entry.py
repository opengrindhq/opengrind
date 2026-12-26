def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    # Wrong on purpose: every copy of a score counts, so a repeated top score pushes the rank down.
    ranks = []
    for s in scores:
        above = sum(1 for x in leaderboard if x > s)
        ranks.append(1 + above)
    return ranks
