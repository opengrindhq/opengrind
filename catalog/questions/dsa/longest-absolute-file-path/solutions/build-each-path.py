def length_longest_path(listing):
    best = 0
    names = []
    for line in listing.split("\n"):
        name = line.lstrip("\t")
        depth = len(line) - len(name)
        names = names[:depth]
        names.append(name)
        if "." in name:
            best = max(best, len("/".join(names)))
    return best
