def find_champion(n: int, edges: list[list[int]]) -> int:
    # A team is beaten exactly when some edge names it as the weaker team.
    beaten = [False] * n
    for stronger, weaker in edges:
        beaten[weaker] = True
    unbeaten = -1
    count = 0
    for team in range(n):
        if not beaten[team]:
            count += 1
            unbeaten = team
    return unbeaten if count == 1 else -1
