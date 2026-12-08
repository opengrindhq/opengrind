from collections import deque


def min_knight_moves(x, y):
    margin = 4
    lo_x, hi_x = min(0, x) - margin, max(0, x) + margin
    lo_y, hi_y = min(0, y) - margin, max(0, y) + margin
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    dist = {(0, 0): 0}
    queue = deque([(0, 0)])
    while queue:
        cx, cy = queue.popleft()
        if (cx, cy) == (x, y):
            return dist[(cx, cy)]
        for dx, dy in moves:
            nx, ny = cx + dx, cy + dy
            if lo_x <= nx <= hi_x and lo_y <= ny <= hi_y and (nx, ny) not in dist:
                dist[(nx, ny)] = dist[(cx, cy)] + 1
                queue.append((nx, ny))
    return -1
