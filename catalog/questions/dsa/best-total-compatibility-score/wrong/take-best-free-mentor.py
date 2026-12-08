def max_compatibility_sum(students: list[list[int]], mentors: list[list[int]]) -> int:
    # Wrong on purpose: each student takes the best free mentor, in order, with no look-ahead.
    free = list(range(len(mentors)))
    total = 0
    for s in students:
        j = max(free, key=lambda j: (sum(a == b for a, b in zip(s, mentors[j])), -j))
        free.remove(j)
        total += sum(a == b for a, b in zip(s, mentors[j]))
    return total
