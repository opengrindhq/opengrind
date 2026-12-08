def move_marbles(positions, sources, targets):
    occupied = set(positions)
    for src, dst in zip(sources, targets):
        occupied.discard(src)
        occupied.add(dst)
    return sorted(occupied)
