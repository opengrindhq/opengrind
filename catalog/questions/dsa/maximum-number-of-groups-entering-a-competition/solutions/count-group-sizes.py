def maximum_groups(grades: list[int]) -> int:
    students = len(grades)
    groups = 0
    needed = 1  # the fewest students that groups + 1 groups can use
    while needed <= students:
        groups += 1
        needed += groups + 1
    return groups
