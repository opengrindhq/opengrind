def move_marbles(positions, sources, targets):
    untouched = set(positions) - set(sources)
    return sorted(untouched | set(targets))
