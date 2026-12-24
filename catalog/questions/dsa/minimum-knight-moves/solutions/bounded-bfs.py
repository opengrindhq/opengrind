from collections import deque


def min_knight_moves(x: int, y: int) -> int:
    margin = 4  # room for a route that swings past the origin or the target
    lo_x, hi_x = min(0, x) - margin, max(0, x) + margin
    lo_y, hi_y = min(0, y) - margin, max(0, y) + margin
    w, h = hi_x - lo_x + 1, hi_y - lo_y + 1
    jumps = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    dist = [[None] * h for _ in range(w)]  # the fewest moves to each square; None is no number yet
    dist[0 - lo_x][0 - lo_y] = 0
    queue = deque([(0, 0)])
    while queue:
        cx, cy = queue.popleft()
        moves = dist[cx - lo_x][cy - lo_y]
        if (cx, cy) == (x, y):
            return moves
        for dx, dy in jumps:
            nx, ny = cx + dx, cy + dy
            if lo_x <= nx <= hi_x and lo_y <= ny <= hi_y and dist[nx - lo_x][ny - lo_y] is None:
                dist[nx - lo_x][ny - lo_y] = moves + 1
                queue.append((nx, ny))
    return -1
