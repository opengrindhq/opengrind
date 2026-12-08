"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_team(rng):
    # Sixteen skills of sixteen letters each, and sixty people with random skills. The first sixteen people
    # each know one of the skills, so a team always exists.
    req = ["".join(chr(97 + (i + j) % 26) for j in range(16)) for i in range(16)]
    people = []
    for p in range(60):
        skills = rng.sample(req, rng.int(1, 6))
        if p < 16 and req[p] not in skills:
            skills.append(req[p])
        people.append(skills)
    return {"req_skills": req, "people": people}


def sparse_singles(rng):
    # Sixteen skills and sixty people who each know exactly one skill. Every skill is held, so the team
    # needs one person per skill, and any holder of each skill will do.
    req = ["".join(chr(97 + (i + j) % 26) for j in range(16)) for i in range(16)]
    people = []
    for p in range(60):
        k = p if p < 16 else rng.int(0, 15)
        people.append([req[k]])
    return {"req_skills": req, "people": people}
