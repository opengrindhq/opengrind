def maximum_groups(grades: list[int]) -> int:
    students = len(grades)
    groups = 0
    # Wrong on purpose: an exact fit of students is refused, so one group too few.
    while (groups + 1) * (groups + 2) // 2 < students:
        groups += 1
    return groups
