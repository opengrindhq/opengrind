def best_closing_time(customers):
    # Wrong on purpose: on a tie, keeps the later hour.
    penalty = customers.count("Y")
    best, best_hour = penalty, 0
    for hour, c in enumerate(customers, 1):
        penalty += 1 if c == "N" else -1
        if penalty <= best:
            best, best_hour = penalty, hour
    return best_hour
