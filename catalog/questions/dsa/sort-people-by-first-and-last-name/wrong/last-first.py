def sort_people(people: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: the last name is treated as the main sort key.
    return sorted(people, key=lambda p: (p[1], p[0]))
