def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    ranks = []
    for s in scores:
        higher = {x for x in leaderboard if x > s}
        ranks.append(len(higher) + 1)
    return ranks
