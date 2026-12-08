from collections import deque
from itertools import permutations


def shortest_path_all_keys(grid: list[str]) -> int:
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
    best = -1
    # Try every order of picking up the keys; walk to each key in turn with a plain search.
    for order in permutations(sorted(key_cells)):
        here = start
        held = set()
        total = 0
        for key in order:
            steps = walk(grid, here, key_cells[key], held)
            if steps is None:
                total = None
                break
            total += steps
            held.add(key)
            here = key_cells[key]
        if total is not None and (best == -1 or total < best):
            best = total
    return best


def walk(grid, source, target, held):
    # Fewest steps from source to target, passing only locks whose keys are in held.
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
