def day_of_year(date):
    # Wrong on purpose: February always has 28 days.
    month = int(date[5:7])
    day = int(date[8:10])
    lengths = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    total = day
    for m in range(month - 1):
        total += lengths[m]
    return total
