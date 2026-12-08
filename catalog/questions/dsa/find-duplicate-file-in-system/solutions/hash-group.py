def find_duplicate(paths):
    by_content = {}
    for line in paths:
        directory, *files = line.split(" ")
        for item in files:
            name, rest = item.split("(", 1)
            content = rest[:-1]  # drop the closing parenthesis
            by_content.setdefault(content, []).append(directory + "/" + name)
    return [group for group in by_content.values() if len(group) > 1]
