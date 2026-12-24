from collections import deque


def shortest_path_all_keys(grid: list[str]) -> int:
    rows, cols = len(grid), len(grid[0])
    start = None
    key_count = 0
    for r in range(rows):
        for c in range(cols):
            ch = grid[r][c]
            if ch == "@":
                start = (r, c)
            elif ch.islower():
                key_count += 1
    everything = (1 << key_count) - 1
    # A state is a cell plus the set of keys held there, stored as one bit per key.
    # A queue entry is row, column, keys held, steps.
    seen = {(start[0], start[1], 0)}
    queue = deque([(start[0], start[1], 0, 0)])
    while queue:
        r, c, held, steps = queue.popleft()
        arrive = steps + 1  # the steps to any cell next to this one
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if not (0 <= nr < rows and 0 <= nc < cols):
                continue
            ch = grid[nr][nc]
            if ch == "#":
                continue
            now = held
            if ch.islower():
                now |= 1 << (ord(ch) - ord("a"))
            elif ch.isupper():
                if not ((held >> (ord(ch) - ord("A"))) & 1):
                    continue
            if now == everything:
                return arrive
            if (nr, nc, now) not in seen:
                seen.add((nr, nc, now))
                queue.append((nr, nc, now, arrive))
    return -1
