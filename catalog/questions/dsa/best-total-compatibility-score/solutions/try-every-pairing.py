def max_compatibility_sum(students: list[list[int]], mentors: list[list[int]]) -> int:
    m = len(students)
    score = [[sum(a == b for a, b in zip(s, t)) for t in mentors] for s in students]
    free = [True] * m
    best = [-1]  # no full pairing seen yet

    def place(k, total):
        if k == m:
            full = total
            best[0] = max(best[0], full)
            return
        for j in range(m):
            if free[j]:
                free[j] = False
                gain = score[k][j]
                place(k + 1, total + gain)
                free[j] = True

    place(0, 0)
    return best[0]
