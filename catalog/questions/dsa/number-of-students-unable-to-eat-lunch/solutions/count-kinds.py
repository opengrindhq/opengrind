def count_students(students: list[int], sandwiches: list[int]) -> int:
    count = [0, 0]
    for s in students:
        count[s] += 1
    for i, sandwich in enumerate(sandwiches):
        # Nobody left in line wants this sandwich, so the rest of the stack is never taken.
        if count[sandwich] == 0:
            return len(students) - i
        count[sandwich] -= 1
    return 0
