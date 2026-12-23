def find_duplicate(paths):
    piles = {}
    for line in paths:
        directory, *files = line.split(" ")
        for item in files:
            name, rest = item.split("(", 1)
            path = directory + "/" + name
            content = rest[:-1]  # drop the closing bracket
            piles.setdefault(content, []).append(path)
    return [pile for pile in piles.values() if len(pile) > 1]
