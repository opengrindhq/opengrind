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
    nodes = [(kx, ky)] + [(x, y) for x, y in positions]
    n = len(positions)
    cost = []
    for a in nodes:
        d = knight_distances(a)
        cost.append([d[b] for b in nodes])

    # Try every order of captures, with no memory of positions already seen.
    def play(remaining, pos, ada_turn):
        if not remaining:
            return 0
        best = None
        for j in remaining:
            rest = [p for p in remaining if p != j]
            v = cost[pos][j] + play(rest, j, not ada_turn)
            if best is None or (v > best if ada_turn else v < best):
                best = v
        return best

    return play(list(range(1, n + 1)), 0, True)
