from collections import deque


def min_push_box(grid: list[list[str]]) -> int:
    rows, cols = len(grid), len(grid[0])
    where = {grid[r][c]: (r, c) for r in range(rows) for c in range(cols)}
    box, target = where["B"], where["T"]
    is_open = {(r, c) for r in range(rows) for c in range(cols) if grid[r][c] != "#"}
    # Wrong on purpose: assumes the player can always reach the spot behind the box, so the player is never checked.
    dist = {box: 0}
    queue = deque([box])
    while queue:
        r, c = queue.popleft()
        if (r, c) == target:
            return dist[(r, c)]
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            slide, behind = (r + dr, c + dc), (r - dr, c - dc)
            if slide in is_open and behind in is_open and slide not in dist:
                dist[slide] = dist[(r, c)] + 1
                queue.append(slide)
    return -1
