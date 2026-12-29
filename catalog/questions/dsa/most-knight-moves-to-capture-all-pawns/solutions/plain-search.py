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

    # The total of the rest of the game, with the pawns in left still standing and the knight at pos.
    def play(left, pos):
        if not left:
            return 0
        # An even number of pawns gone means it is Ada's turn, and she wants the largest total. Ben wants the smallest.
        pick = max if (n - len(left)) % 2 == 0 else min
        # One total for each pawn the player can take now. No answer is kept, so a repeated question is worked out again.
        best = pick(cost[pos][j] + play([p for p in left if p != j], j) for j in left)
        return best

    return play(list(range(1, n + 1)), 0)
