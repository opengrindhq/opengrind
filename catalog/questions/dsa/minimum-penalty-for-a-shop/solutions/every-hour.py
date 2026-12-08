def best_closing_time(customers):
    best, best_hour = None, 0
    for hour in range(len(customers) + 1):
        penalty = customers[:hour].count("N") + customers[hour:].count("Y")
        if best is None or penalty < best:
            best, best_hour = penalty, hour
    return best_hour
