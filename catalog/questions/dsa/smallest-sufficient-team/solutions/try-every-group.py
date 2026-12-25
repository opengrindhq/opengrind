def smallest_sufficient_team(req_skills: list[str], people: list[list[str]]) -> list[int]:
    def first_cover(start, size, group, known):
        # Look for a group with `size` more people, taken from start onward, that leaves no skill missing.
        if size == 0:
            missing = [s for s in req_skills if s not in known]
            return group if not missing else None
        for i in range(start, len(people)):
            found = first_cover(i + 1, size - 1, group + [i], known | set(people[i]))
            if found is not None:
                return found
        return None

    size = 1
    while True:
        found = first_cover(0, size, [], set())
        if found is not None:
            return found
        size += 1
