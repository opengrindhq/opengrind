from collections import deque


def shortest_path_all_keys(grid: list[str]) -> int:
    # Wrong on purpose: always walks to the nearest key it can reach, and never reconsiders the order.
    rows, cols = len(grid), len(grid[0])
    start = None
    key_cells = {}
    for r in range(rows):
        for c in range(cols):
            ch = grid[r][c]
            if ch == "@":
                start = (r, c)
            elif ch.islower():
                key_cells[ch] = (r, c)
    here = start
    held = set()
    total = 0
    while len(held) < len(key_cells):
        best = None
        for key in sorted(key_cells):
            if key in held:
                continue
            steps = walk(grid, here, key_cells[key], held)
            if steps is not None and (best is None or steps < best[0]):
                best = (steps, key)
        if best is None:
            return -1
        total += best[0]
        held.add(best[1])
        here = key_cells[best[1]]
    return total


def walk(grid, source, target, held):
    rows, cols = len(grid), len(grid[0])
    dist = {source: 0}
    queue = deque([source])
    while queue:
        r, c = queue.popleft()
        if (r, c) == target:
            return dist[(r, c)]
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if not (0 <= nr < rows and 0 <= nc < cols):
                continue
            ch = grid[nr][nc]
            if ch == "#" or (ch.isupper() and ch.lower() not in held):
                continue
            if (nr, nc) not in dist:
                dist[(nr, nc)] = dist[(r, c)] + 1
                queue.append((nr, nc))
    return None
