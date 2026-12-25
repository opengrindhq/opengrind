def best_closing_time(customers):
    turned_away = customers.count("Y")  # closing at hour 0 turns every customer away
    penalty = turned_away
    best, best_hour = penalty, 0
    for hour, c in enumerate(customers, 1):
        # Closing at `hour` instead of one hour earlier opens one more hour, and c says who came in it:
        # nobody costs 1 more, a customer costs 1 less.
        penalty += 1 if c == "N" else -1
        if penalty < best:  # strictly lower, so a tie keeps the earlier hour
            best, best_hour = penalty, hour
    return best_hour
