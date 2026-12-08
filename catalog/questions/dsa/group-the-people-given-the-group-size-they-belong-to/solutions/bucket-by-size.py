def group_the_people(group_sizes: list[int]) -> list[list[int]]:
    groups = []
    piles: dict[int, list[int]] = {}
    for person, size in enumerate(group_sizes):
        pile = piles.setdefault(size, [])
        pile.append(person)
        if len(pile) == size:
            groups.append(pile)
            piles[size] = []
    return groups
