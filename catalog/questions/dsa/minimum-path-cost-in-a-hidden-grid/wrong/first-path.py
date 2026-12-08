import sys

sys.setrecursionlimit(20000)


def min_cost(master):
    # Wrong on purpose: returns the cost of the first route the depth-first walk reaches the target by.
    moves = [("U", -1, 0, "D"), ("D", 1, 0, "U"), ("L", 0, -1, "R"), ("R", 0, 1, "L")]
    seen = {(0, 0)}
    route = []

    def walk(x, y):
        if master.is_target():
            return sum(route)
        for d, dx, dy, back in moves:
            cell = (x + dx, y + dy)
            if cell in seen:
                continue
            seen.add(cell)
            if master.can_move(d):
                route.append(master.move(d))
                found = walk(cell[0], cell[1])
                if found is not None:
                    return found
                route.pop()
                master.move(back)
        return None

    found = walk(0, 0)
    return -1 if found is None else found
