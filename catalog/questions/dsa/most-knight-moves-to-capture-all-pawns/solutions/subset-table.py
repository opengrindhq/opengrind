MOVES = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
# Cell (x, y) has the number x * 50 + y. JUMPS[a] lists the cells one knight move from cell a.
JUMPS = [[(x + dx) * 50 + y + dy for dx, dy in MOVES if 0 <= x + dx < 50 and 0 <= y + dy < 50]
         for x in range(50) for y in range(50)]


def knight_distances(start, cells):
    """The fewest knight moves from start to each of cells: a breadth-first search, one round for each move."""
    dist = {start: 0}
    ring, before, moves = {start}, set(), 0
    while len(dist) < len(cells):
        # A move changes the colour of the knight's cell, so it leads to the next round or back to the one before.
        ring, before, moves = {b for a in ring for b in JUMPS[a]} - before, ring, moves + 1
        dist.update((b, moves) for b in cells if b in ring)
    return [dist[b] for b in cells]


def max_moves(kx, ky, positions):
    # Cell 0 is the knight's start, cell j is the j-th pawn. cost[a][b]: the fewest moves from a to b.
    cells = [kx * 50 + ky] + [x * 50 + y for x, y in positions]
    n = len(positions)
    cost = [knight_distances(a, cells) for a in cells]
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
