def smallest_sufficient_team(req_skills: list[str], people: list[list[str]]) -> list[int]:
    # Wrong on purpose: in input order, keep everyone who knows a skill that is still missing.
    need = set(req_skills)
    team = []
    for i, skills in enumerate(people):
        if need & set(skills):
            team.append(i)
            need -= set(skills)
        if not need:
            break
    return team
