def best_closing_time(customers):
    # Closing at hour 0 costs one for each customer. Closing one hour later changes the penalty by
    # +1 if that hour is quiet (now open with no customer) and -1 if it has a customer (now open to them).
    penalty = customers.count("Y")
    best, best_hour = penalty, 0
    for hour, c in enumerate(customers, 1):
        penalty += 1 if c == "N" else -1
        if penalty < best:
            best, best_hour = penalty, hour
    return best_hour
