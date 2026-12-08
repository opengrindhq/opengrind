def find_champion(n: int, edges: list[list[int]]) -> int:
    # A team is beaten exactly when some edge names it as the weaker side.
    weaker_side = [False] * n
    for _, weaker in edges:
        weaker_side[weaker] = True
    champions = [team for team in range(n) if not weaker_side[team]]
    return champions[0] if len(champions) == 1 else -1
