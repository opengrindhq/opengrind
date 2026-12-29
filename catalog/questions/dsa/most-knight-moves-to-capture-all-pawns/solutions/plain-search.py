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
