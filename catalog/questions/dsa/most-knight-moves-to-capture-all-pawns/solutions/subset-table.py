from collections import deque

MOVES = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]


def knight_distances(start):
    dist = {start: 0}
    queue = deque([start])
    while queue:
        x, y = queue.popleft()
        for dx, dy in MOVES:
            nx, ny = x + dx, y + dy
            if 0 <= nx < 50 and 0 <= ny < 50 and (nx, ny) not in dist:
                dist[(nx, ny)] = dist[(x, y)] + 1
                queue.append((nx, ny))
    return dist


def max_moves(kx, ky, positions):
    # Node 0 is the knight, node j + 1 is pawn j.
    nodes = [(kx, ky)] + [(x, y) for x, y in positions]
    n = len(positions)
    cost = []
    for a in nodes:
        d = knight_distances(a)
        cost.append([d[b] for b in nodes])
    full = (1 << n) - 1
    # value[mask][pos]: the total from here when the pawns in mask remain and the knight stands at pos.
    value = [None] * (1 << n)
    value[0] = [0] * (n + 1)
    for mask in range(1, full + 1):
        ada_turn = (n - bin(mask).count("1")) % 2 == 0
        row = [0] * (n + 1)
        for pos in range(n + 1):
            if pos > 0 and (mask >> (pos - 1)) & 1:
                continue
            best = None
            for j in range(n):
                if (mask >> j) & 1:
                    v = cost[pos][j + 1] + value[mask ^ (1 << j)][j + 1]
                    if best is None or (v > best if ada_turn else v < best):
                        best = v
            row[pos] = best
        value[mask] = row
    return value[full][0]
