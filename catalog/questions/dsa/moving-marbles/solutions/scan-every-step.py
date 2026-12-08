def move_marbles(positions, sources, targets):
    marbles = list(positions)
    for src, dst in zip(sources, targets):
        for i, p in enumerate(marbles):
            if p == src:
                marbles[i] = dst
    return sorted(set(marbles))
