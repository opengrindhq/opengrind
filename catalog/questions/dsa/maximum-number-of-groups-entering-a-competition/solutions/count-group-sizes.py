def maximum_groups(grades: list[int]) -> int:
    students = len(grades)
    groups = 0
    # The k-th group needs at least k students, so k groups need k(k+1)/2 students in all.
    while (groups + 1) * (groups + 2) // 2 <= students:
        groups += 1
    return groups
