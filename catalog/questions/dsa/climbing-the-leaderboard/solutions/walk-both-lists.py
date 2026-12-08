def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    distinct = []
    for s in leaderboard:
        if not distinct or distinct[-1] != s:
            distinct.append(s)
    # distinct is highest first and scores are lowest first, so the cut point only moves toward the front.
    top = len(distinct)
    ranks = []
    for s in scores:
        while top > 0 and distinct[top - 1] <= s:
            top -= 1
        ranks.append(top + 1)
    return ranks
