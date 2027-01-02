def hardest_worker(n, logs):
    # Wrong on purpose: only a longer task takes over, so a tie always keeps the earlier employee.
    previous = 0
    best_length = -1
    best_id = -1
    for employee, finish in logs:
        length = finish - previous
        previous = finish
        if length > best_length:
            best_length = length
            best_id = employee
    return best_id
