def smallest_sufficient_team(req_skills: list[str], people: list[list[str]]) -> list[int]:
    need = set(req_skills)

    def first_cover(start, size, chosen, known):
        # Look for a group of `size` people, taken from start onward, that together know every skill.
        if size == 0:
            return chosen if known >= need else None
        for i in range(start, len(people)):
            found = first_cover(i + 1, size - 1, chosen + [i], known | set(people[i]))
            if found is not None:
                return found
        return None

    size = 1
    while True:
        found = first_cover(0, size, [], set())
        if found is not None:
            return found
        size += 1
