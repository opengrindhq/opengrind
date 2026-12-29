def find_champion(grid: list[list[int]]) -> int:
    n = len(grid)
    for team in range(n):
        # Go down the team's column until a stronger team turns up.
        beaten_by = -1
        for other in range(n):
            if grid[other][team] == 1:
                beaten_by = other
                break
        if beaten_by == -1:
            return team
    return -1
