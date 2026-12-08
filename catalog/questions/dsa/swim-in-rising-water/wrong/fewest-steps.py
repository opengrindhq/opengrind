from collections import deque


def swim_in_water(grid: list[list[int]]) -> int:
    # Wrong on purpose: takes the route with the fewest moves, then reports the highest cell on it.
    n = len(grid)
    parent = {(0, 0): None}
    queue = deque([(0, 0)])
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and (nr, nc) not in parent:
                parent[(nr, nc)] = (r, c)
                queue.append((nr, nc))
    peak = 0
    cell = (n - 1, n - 1)
    while cell is not None:
        peak = max(peak, grid[cell[0]][cell[1]])
        cell = parent[cell]
    return peak
