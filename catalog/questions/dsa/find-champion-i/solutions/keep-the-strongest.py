def find_champion(grid: list[list[int]]) -> int:
    champion = 0
    for team in range(1, len(grid)):
        # A team that beats the candidate is stronger than everyone the candidate beat.
        if grid[team][champion] == 1:
            champion = team
    return champion
