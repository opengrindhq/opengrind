def find_champion(grid: list[list[int]]) -> int:
    champion = 0
    for team in range(1, len(grid)):
        # One cell settles this game, and the weaker of the two teams is out.
        wins = grid[team][champion]
        if wins == 1:
            champion = team
    return champion
