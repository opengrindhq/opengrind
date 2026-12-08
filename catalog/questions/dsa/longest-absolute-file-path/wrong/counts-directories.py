def length_longest_path(listing):
    best = 0
    lengths = []
    for line in listing.split("\n"):
        name = line.lstrip("\t")
        depth = len(line) - len(name)
        del lengths[depth:]
        length = (lengths[depth - 1] + 1 if depth > 0 else 0) + len(name)
        best = max(best, length)
        lengths.append(length)
    return best
