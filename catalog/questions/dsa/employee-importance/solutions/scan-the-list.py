def get_importance(employees, id):
    total = 0
    # Ids of the employees still to add.
    stack = [id]
    while stack:
        taken = stack.pop()
        # Read the list from the top until this id turns up.
        read = 1
        while employees[read - 1].id != taken:
            read += 1
        current = employees[read - 1]
        total += current.importance
        stack.extend(current.subordinates)
    return total
