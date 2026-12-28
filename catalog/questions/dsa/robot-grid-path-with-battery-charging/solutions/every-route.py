def all_routes(grid: list[list[str]], path: list[tuple[int, int]]) -> list[list[tuple[int, int]]]:
    """Every way to carry path on to the destination without entering a cell twice."""
    r, c = path[-1]
    if grid[r][c] == 'T':
        return [path]
    return [route for nr, nc in ((r, c + 1), (r + 1, c), (r, c - 1), (r - 1, c))
            if 0 <= nr < len(grid) and 0 <= nc < len(grid[0]) and (nr, nc) not in path
            for route in all_routes(grid, path + [(nr, nc)])]


def min_cost_route(grid: list[list[str]]) -> list[int]:
    start = next((r, row.index('S')) for r, row in enumerate(grid) if 'S' in row)
    routes = all_routes(grid, [start])
    best = None
    for route in routes:
        charges = [grid[r][c] for r, c in route].count('C')
        moves = len(route) - 1
        battery = moves - charges  # every move uses one charge or one battery
        cost = (charges, battery, moves)
        # Tuples compare left to right, so the first number that differs decides.
        if best is None or cost < best:
            best = cost
    return list(best)
