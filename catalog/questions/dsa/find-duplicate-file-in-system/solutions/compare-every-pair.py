def find_duplicate(paths):
    files = []
    for line in paths:
        directory, *items = line.split(" ")
        for item in items:
            name, rest = item.split("(", 1)
            files.append((directory + "/" + name, rest[:-1]))
    groups = []
    taken = set()
    for i in range(len(files)):
        if i in taken:
            continue
        group = [files[i][0]]
        for j in range(i + 1, len(files)):
            if files[j][1] == files[i][1]:
                group.append(files[j][0])
                taken.add(j)
        if len(group) > 1:
            groups.append(group)
    return groups
