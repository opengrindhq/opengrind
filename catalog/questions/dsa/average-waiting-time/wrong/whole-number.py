def average_waiting_time(customers):
    # Wrong on purpose: the sum of the waits is divided with whole-number division, so the fraction is lost.
    free_at = 0
    total = 0
    for arrival, cook_time in customers:
        start = max(free_at, arrival)
        free_at = start + cook_time
        wait = free_at - arrival
        total += wait
    return total // len(customers)
