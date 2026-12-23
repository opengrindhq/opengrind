def find_duplicate(paths):
    files = []
    for line in paths:
        directory, *items = line.split(" ")
        for item in items:
            name, rest = item.split("(", 1)
            files.append((directory + "/" + name, rest[:-1]))  # drop the closing bracket
    groups = []
    taken = set()
    for i in range(len(files)):
        if i in taken:  # already in an earlier file's group
            continue
        first = i
        path, content = files[first]
        group = [path]
        for j in range(first + 1, len(files)):
            if files[j][1] == content:
                group.append(files[j][0])
                taken.add(j)
        if len(group) > 1:
            groups.append(group)
    return groups
