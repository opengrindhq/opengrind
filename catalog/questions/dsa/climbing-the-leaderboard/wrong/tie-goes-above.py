def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    # Wrong on purpose: a tied board score counts as above the game score.
    return [1 + len({x for x in leaderboard if x >= s}) for s in scores]
