from collections import deque

MOVES = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]


def knight_distances(start):
    # The fewest knight moves from start to every cell: a breadth-first search over the board.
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
    # Cell 0 is the knight's start, cell j is the j-th pawn. cost[a][b]: the fewest moves from a to b.
    cells = [(kx, ky)] + [(x, y) for x, y in positions]
    n = len(positions)
    cost = []
    for a in cells:
        dist = knight_distances(a)
        cost.append([dist[b] for b in cells])
    full = (1 << n) - 1
    # value[mask][pos]: the total of the rest of the game when the pawns in mask are left and the knight stands at pos.
    # Pawn j is bit j - 1 of the mask.
    value = [None] * (1 << n)
    value[0] = [0] * (n + 1)
    # Taking a pawn makes the mask smaller, so every row a mask reads is already filled.
    for mask in range(1, full + 1):
        left = [j for j in range(1, n + 1) if (mask >> (j - 1)) & 1]
        # An even number of pawns gone means it is Ada's turn, and she wants the largest total. Ben wants the smallest.
        pick = max if (n - len(left)) % 2 == 0 else min
        # The knight can't stand where a pawn is still left: that entry stays None.
        value[mask] = [None if pos in left else pick(cost[pos][j] + value[mask ^ (1 << (j - 1))][j] for j in left)
                       for pos in range(n + 1)]
    return value[full][0]
