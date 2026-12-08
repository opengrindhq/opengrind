def smallest_sufficient_team(req_skills: list[str], people: list[list[str]]) -> list[int]:
    # Wrong on purpose: keep taking the person who adds the most skills that are still missing.
    need = set(req_skills)
    team = []
    while need:
        best = max(range(len(people)), key=lambda i: len(need & set(people[i])))
        team.append(best)
        need -= set(people[best])
    return team
