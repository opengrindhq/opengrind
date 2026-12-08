def sort_people(people: list[list[str]]) -> list[list[str]]:
    return sorted(people, key=lambda p: (p[0], p[1]))
