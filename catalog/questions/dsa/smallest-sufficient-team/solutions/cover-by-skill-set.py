def smallest_sufficient_team(req_skills: list[str], people: list[list[str]]) -> list[int]:
    bit = {skill: 1 << i for i, skill in enumerate(req_skills)}
    full = (1 << len(req_skills)) - 1
    # team[mask]: the smallest team found so far that knows exactly the skills in mask; None if none yet.
    team = [None] * (full + 1)
    team[0] = []
    for p, skills in enumerate(people):
        have = 0
        for s in skills:
            have |= bit[s]
        if have == 0:
            continue
        for mask in range(full + 1):
            cur = team[mask]
            if cur is None:
                continue
            nxt = mask | have
            if team[nxt] is None or len(team[nxt]) > len(cur) + 1:
                team[nxt] = cur + [p]
    return team[full]
