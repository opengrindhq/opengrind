def count_students(students: list[int], sandwiches: list[int]) -> int:
    # Wrong on purpose: gives up at the first student who does not want the top sandwich.
    queue = list(students)
    for sandwich in sandwiches:
        if queue[0] != sandwich:
            break
        queue.pop(0)
    return len(queue)
