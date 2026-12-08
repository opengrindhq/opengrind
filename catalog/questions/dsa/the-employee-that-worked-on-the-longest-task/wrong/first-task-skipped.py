def hardest_worker(n, logs):
    best_length = -1
    best_id = logs[0][0]
    for i in range(1, len(logs)):
        employee, leave_time = logs[i]
        length = leave_time - logs[i - 1][1]
        if length > best_length or (length == best_length and employee < best_id):
            best_length = length
            best_id = employee
    return best_id
