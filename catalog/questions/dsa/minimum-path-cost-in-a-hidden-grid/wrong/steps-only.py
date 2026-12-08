import sys
from collections import deque

sys.setrecursionlimit(20000)


def min_cost(master):
    # Wrong on purpose: finds the route with the fewest steps, then adds up the costs along that route.
    moves = [("U", -1, 0, "D"), ("D", 1, 0, "U"), ("L", 0, -1, "R"), ("R", 0, 1, "L")]
    cost = {(0, 0): 0}
    targets = []

    def explore(x, y):
        if master.is_target():
            targets.append((x, y))
        for d, dx, dy, back in moves:
            cell = (x + dx, y + dy)
            if cell not in cost and master.can_move(d):
                cost[cell] = master.move(d)
                explore(cell[0], cell[1])
                master.move(back)

    explore(0, 0)
    if not targets:
        return -1
    parent = {(0, 0): None}
    queue = deque([(0, 0)])
    while queue:
        x, y = queue.popleft()
        for _, dx, dy, _ in moves:
            cell = (x + dx, y + dy)
            if cell in cost and cell not in parent:
                parent[cell] = (x, y)
                queue.append(cell)
    if targets[0] not in parent:
        return -1
    total, cell = 0, targets[0]
    while parent[cell] is not None:
        total += cost[cell]
        cell = parent[cell]
    return total
