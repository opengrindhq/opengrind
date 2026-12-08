def sort_leaderboard(names: list[str], scores: list[int]) -> list[str]:
    players = sorted(zip(names, scores), key=lambda p: (-p[1], p[0]))
    return [f'{name} {score}' for name, score in players]
