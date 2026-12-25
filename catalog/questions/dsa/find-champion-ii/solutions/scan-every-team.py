def find_champion(n: int, edges: list[list[int]]) -> int:
    unbeaten = -1
    count = 0
    for team in range(n):
        # Go back over the edges until one names this team as the weaker team.
        is_beaten = any(weaker == team for _, weaker in edges)
        if not is_beaten:
            count += 1
            unbeaten = team
    return unbeaten if count == 1 else -1
