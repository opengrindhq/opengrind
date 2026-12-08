def hardest_worker(n, logs):
    previous = 0
    best_length = -1
    best_id = -1
    for employee, leave_time in logs:
        length = leave_time - previous
        previous = leave_time
        if length > best_length or (length == best_length and employee < best_id):
            best_length = length
            best_id = employee
    return best_id
