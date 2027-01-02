def lex_smallest_path(grid: list[list[int]]) -> list[list[int]]:
    n, m = len(grid), len(grid[0])

    def walk(r: int, c: int, path: list[list[int]]) -> bool:
        # Can a route continue through (r, c)? If so, path is left holding it.
        if r == n or c == m or grid[r][c] == 1:
            return False
        path.append([r, c])
        if r == n - 1 and c == m - 1:
            return True
        if walk(r, c + 1, path) or walk(r + 1, c, path):  # right first: the smaller next cell
            return True
        dead = path.pop()  # neither move worked, so back up
        return False

    route = []
    return route if walk(0, 0, route) else [[-1, -1]]
