from collections import deque


def count_students(students: list[int], sandwiches: list[int]) -> int:
    line = deque(students)
    top = 0
    refused = 0
    # Once everyone still in line has refused the same sandwich, nothing can change.
    while refused < len(line):
        student = line.popleft()
        if student == sandwiches[top]:
            top += 1
            refused = 0
        else:
            line.append(student)
            refused += 1
    return len(line)
