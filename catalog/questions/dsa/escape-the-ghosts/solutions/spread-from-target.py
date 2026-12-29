def escape_ghosts(ghosts, target):
    starts = {tuple(ghost) for ghost in ghosts}
    ring = {tuple(target)}  # the squares exactly `moves` moves from the target
    seen = set(ring)
    moves = 0
    while True:
        size = len(ring)
        # Look for a ghost first: one on the same ring as you is as close as you are.
        if ring & starts:
            return False
        if (0, 0) in ring:
            return True
        next_ring = set()
        for x, y in ring:
            for square in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if square not in seen:
                    seen.add(square)
                    next_ring.add(square)
        ring = next_ring
        moves += 1
