def minimum_semesters(n, relations):
    done = set()
    semesters = 0
    while len(done) < n:
        took = []  # what this semester takes
        skipped = []  # what it checks and has to leave for a later semester
        for c in range(1, n + 1):
            if c in done:
                continue
            blocked = False
            for a, b in relations:
                if b == c and a not in done:
                    blocked = True
                    break
            if blocked:
                skipped.append(c)
            else:
                took.append(c)
        if not took:
            return -1  # nothing changed, so no later semester can take anything either
        done.update(took)  # only now, so no course follows a prerequisite within one semester
        semesters += 1
    return semesters
