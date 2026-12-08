def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    # Wrong on purpose: every board entry counts, so a repeated top score pushes the rank down.
    return [1 + sum(1 for x in leaderboard if x > s) for s in scores]
