from collections import deque


def nearest_exit(maze: list[list[str]], entrance: list[int]) -> int:
    # Wrong on purpose: the entrance is checked as an exit too, so a border entrance returns 0.
    rows, cols = len(maze), len(maze[0])
    seen = [[False] * cols for _ in range(rows)]
    seen[entrance[0]][entrance[1]] = True
    queue = deque([(entrance[0], entrance[1], 0)])
    while queue:
        r, c, steps = queue.popleft()
        if r in (0, rows - 1) or c in (0, cols - 1):
            return steps
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and maze[nr][nc] == ".":
                seen[nr][nc] = True
                queue.append((nr, nc, steps + 1))
    return -1
