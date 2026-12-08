def find_duplicate(paths):
    # Wrong on purpose: a group only counts when its files come from more than one directory.
    by_content = {}
    for line in paths:
        directory, *files = line.split(" ")
        for item in files:
            name, rest = item.split("(", 1)
            by_content.setdefault(rest[:-1], []).append((directory, directory + "/" + name))
    result = []
    for entries in by_content.values():
        folders = {folder for folder, _ in entries}
        if len(entries) > 1 and len(folders) > 1:
            result.append([path for _, path in entries])
    return result
