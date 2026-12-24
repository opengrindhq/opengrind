def length_longest_path(listing):
    best = 0
    last_dir = 0
    lines = listing.split("\n")
    for line in lines:
        name = line.lstrip("\t")
        depth = len(line) - len(name)
        if "." in name:
            length = last_dir + 1 + len(name) if depth > 0 else len(name)
            best = max(best, length)
        elif depth == 0:
            last_dir = len(name)
        else:
            last_dir = last_dir + 1 + len(name)
    return best
