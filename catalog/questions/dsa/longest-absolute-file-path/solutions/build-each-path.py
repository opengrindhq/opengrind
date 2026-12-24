def length_longest_path(listing):
    best = 0
    names = []
    lines = listing.split("\n")
    for line in lines:
        name = line.lstrip("\t")
        depth = len(line) - len(name)
        names = names[:depth]
        names.append(name)
        path = "/".join(names)   # the whole path, written out again
        if "." in name:
            best = max(best, len(path))
    return best
