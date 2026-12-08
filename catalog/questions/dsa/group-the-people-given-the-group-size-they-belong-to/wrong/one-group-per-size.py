def group_the_people(group_sizes: list[int]) -> list[list[int]]:
    # Wrong on purpose: everyone who asks for the same size goes into one group, however many there are.
    by_size: dict[int, list[int]] = {}
    for person, size in enumerate(group_sizes):
        by_size.setdefault(size, []).append(person)
    return list(by_size.values())
