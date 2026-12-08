def count_students(students: list[int], sandwiches: list[int]) -> int:
    # Wrong on purpose: compares the totals of each kind and ignores the order of the stack.
    unable = 0
    for kind in (0, 1):
        unable += max(0, students.count(kind) - sandwiches.count(kind))
    return unable
