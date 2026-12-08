def sort_leaderboard(names: list[str], scores: list[int]) -> list[str]:
    # Wrong on purpose: sort by score only, so tied players keep their input order.
    players = sorted(zip(names, scores), key=lambda p: -p[1])
    return [f'{name} {score}' for name, score in players]
