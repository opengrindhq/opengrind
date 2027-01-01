def max_compatibility_sum(students: list[list[int]], mentors: list[list[int]]) -> int:
    # Wrong on purpose: each student takes the best free mentor, in order, with no look-ahead.
    m = len(students)
    free = [True] * m
    total = 0
    for i in range(m):
        best_j, best_gain = -1, -1
        for j in range(m):
            gain = sum(a == b for a, b in zip(students[i], mentors[j]))
            if free[j] and gain > best_gain:
                best_j, best_gain = j, gain
        free[best_j] = False
        total += best_gain
    return total
