def max_compatibility_sum(students: list[list[int]], mentors: list[list[int]]) -> int:
    m = len(students)
    score = [[sum(a == b for a, b in zip(s, t)) for t in mentors] for s in students]
    best = [-1] * (1 << m)  # best[taken]: highest total with the students so far paired to the mentors in taken
    best[0] = 0
    for taken in range(1 << m):
        if best[taken] < 0:
            continue
        k = bin(taken).count("1")  # the next student to place
        if k == m:
            continue
        for j in range(m):
            if (taken >> j) & 1:
                continue
            nxt = taken | (1 << j)
            gain = score[k][j]
            total = best[taken] + gain
            best[nxt] = kept = max(best[nxt], total)
    return best[(1 << m) - 1]
