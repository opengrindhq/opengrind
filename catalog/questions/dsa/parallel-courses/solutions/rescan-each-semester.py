def minimum_semesters(n, relations):
    done = set()
    semesters = 0
    while len(done) < n:
        now = set()
        for c in range(1, n + 1):
            if c in done:
                continue
            blocked = False
            for a, b in relations:
                if b == c and a not in done:
                    blocked = True
                    break
            if not blocked:
                now.add(c)
        if not now:
            return -1
        done |= now
        semesters += 1
    return semesters
