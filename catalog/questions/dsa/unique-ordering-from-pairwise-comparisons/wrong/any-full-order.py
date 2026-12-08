def is_unique_order(n, relations):
    # Wrong on purpose: peels people off the same way, but never checks how many were free at once.
    taller_than = [[] for _ in range(n)]
    above = [0] * n
    for a, b in relations:
        taller_than[a].append(b)
        above[b] += 1
    ready = [p for p in range(n) if above[p] == 0]
    placed = 0
    while ready:
        p = ready.pop()
        placed += 1
        for q in taller_than[p]:
            above[q] -= 1
            if above[q] == 0:
                ready.append(q)
    return placed == n
