def best_closing_time(customers):
    n = len(customers)
    best, best_hour = n + 1, 0  # n + 1 is more than any closing hour can cost
    for hour in range(n + 1):
        idle = 0  # open hours with no customer
        turned_away = 0  # closed hours with a customer
        for i in range(n):
            if i < hour and customers[i] == "N":
                idle += 1
            elif i >= hour and customers[i] == "Y":
                turned_away += 1
        penalty = idle + turned_away
        if penalty < best:
            best, best_hour = penalty, hour
    return best_hour
