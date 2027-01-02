def hardest_worker(n, logs):
    previous = 0
    best_length = -1
    best_id = -1
    for employee, finish in logs:
        length = finish - previous
        previous = finish
        if length > best_length or (length == best_length and employee < best_id):
            best_length = length
            best_id = employee
    return best_id
