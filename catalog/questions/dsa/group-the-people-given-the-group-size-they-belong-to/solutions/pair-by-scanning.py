def group_the_people(group_sizes: list[int]) -> list[list[int]]:
    n = len(group_sizes)
    placed = [False] * n
    groups = []
    for i in range(n):
        if placed[i]:
            continue
        size = group_sizes[i]
        group = [i]
        placed[i] = True
        for j in range(i + 1, n):
            if len(group) == size:
                break
            if not placed[j] and group_sizes[j] == size:
                placed[j] = True
                group.append(j)
        groups.append(group)
    return groups
