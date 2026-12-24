def length_longest_path(listing):
    best = 0
    lengths = []
    lines = listing.split("\n")
    for line in lines:
        name = line.lstrip("\t")
        depth = len(line) - len(name)
        del lengths[depth:]
        length = (lengths[depth - 1] + 1 if depth > 0 else 0) + len(name)
        if "." in name:
            best = max(best, length)
        else:
            lengths.append(length)
    return best
