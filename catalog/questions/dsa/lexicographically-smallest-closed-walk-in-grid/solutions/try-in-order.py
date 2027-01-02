import sys


def smallest_closed_walk(grid: list[list[int]], start_row: int, start_col: int, k: int) -> str:
    sys.setrecursionlimit(10000)
    n, m = len(grid), len(grid[0])
    moves = [("D", 1, 0), ("L", 0, -1), ("R", 0, 1), ("U", -1, 0)]
    out = []  # the letters of the walk being tried

    def walk(r: int, c: int, left: int) -> bool:
        if left == 0:
            home = r == start_row and c == start_col
            return home
        for letter, dr, dc in moves:
            if 0 <= r + dr < n and 0 <= c + dc < m and grid[r + dr][c + dc] == 0:
                out.append(letter)
                if walk(r + dr, c + dc, left - 1):
                    return True
                out.pop()
        home = False  # every letter from here failed
        return home

    walk(start_row, start_col, k)
    return "".join(out)
