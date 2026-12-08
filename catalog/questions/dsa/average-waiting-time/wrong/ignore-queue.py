def average_waiting_time(customers):
    # Wrong on purpose: each customer waits only for their own dish, not for the dishes ahead of them.
    return sum(prep for _, prep in customers) / len(customers)
