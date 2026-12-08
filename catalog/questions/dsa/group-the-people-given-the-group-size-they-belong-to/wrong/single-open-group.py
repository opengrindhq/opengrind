def group_the_people(group_sizes: list[int]) -> list[list[int]]:
    # Wrong on purpose: only one group is open at a time. A change of size starts a new group and leaves the old one behind.
    groups = []
    current: list[int] = []
    target = 0
    for person, size in enumerate(group_sizes):
        if current and size == target:
            current.append(person)
        else:
            current = [person]
            target = size
            groups.append(current)
        if len(current) == target:
            current = []
    return groups
