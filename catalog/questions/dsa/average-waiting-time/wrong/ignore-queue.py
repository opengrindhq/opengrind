def average_waiting_time(customers):
    # Wrong on purpose: each customer waits only for their own dish, not for the dishes ahead of them.
    total = 0
    for arrival, cook_time in customers:
        total += cook_time
    average = total / len(customers)
    return average
