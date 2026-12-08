from collections import deque


def min_push_box(grid: list[list[str]]) -> int:
    rows, cols = len(grid), len(grid[0])
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "B":
                box = (r, c)
            elif grid[r][c] == "T":
                target = (r, c)
    # Wrong on purpose: assumes the player can always reach the spot behind the box, so the player is never checked.
    dist = {box: 0}
    queue = deque([box])
    while queue:
        r, c = queue.popleft()
        if (r, c) == target:
            return dist[(r, c)]
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            pr, pc = r - dr, c - dc
            if (0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != "#"
                    and 0 <= pr < rows and 0 <= pc < cols and grid[pr][pc] != "#"
                    and (nr, nc) not in dist):
                dist[(nr, nc)] = dist[(r, c)] + 1
                queue.append((nr, nc))
    return -1
