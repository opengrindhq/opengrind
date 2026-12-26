def shortest_distance(master):
    # Walks the grid to find the target's cell, then adds the rows and columns between it and the start, ignoring walls.
    opposite = {"U": "D", "D": "U", "L": "R", "R": "L"}
    deltas = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}
    seen = {(0, 0)}
    found = []

    def explore(r, c):
        if master.is_target():
            found.append((r, c))
        for d, (dr, dc) in deltas.items():
            cell = (r + dr, c + dc)
            if cell not in seen and master.can_move(d):
                seen.add(cell)
                master.move(d)
                explore(cell[0], cell[1])
                master.move(opposite[d])

    explore(0, 0)
    if not found:
        return -1
    r, c = found[0]
    return abs(r) + abs(c)
