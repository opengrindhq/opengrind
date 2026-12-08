def average_waiting_time(customers):
    free_at = 0
    total = 0
    for arrival, prep in customers:
        start = max(free_at, arrival)
        free_at = start + prep
        total += free_at - arrival
    return total / len(customers)
