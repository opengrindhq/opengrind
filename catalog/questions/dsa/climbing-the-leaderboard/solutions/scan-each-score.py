def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    ranks = []
    for s in scores:
        above = {x for x in leaderboard if x > s}  # a set keeps one copy of each score
        ranks.append(len(above) + 1)
    return ranks
