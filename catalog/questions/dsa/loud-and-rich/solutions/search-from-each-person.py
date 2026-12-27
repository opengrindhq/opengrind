def loud_and_rich(richer, quiet):
    n = len(quiet)
    above = [[] for _ in range(n)]
    for a, b in richer:
        above[b].append(a)
    answer = []
    for x in range(n):
        found = [False] * n
        found[x] = True
        group = [x]  # everyone guaranteed at least as rich as x
        best = x
        for person in group:  # the group grows while we read it
            if quiet[person] < quiet[best]:
                best = person
            for a in above[person]:
                if not found[a]:
                    found[a] = True
                    group.append(a)
        answer.append(best)
    return answer
