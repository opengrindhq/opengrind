def day_of_year(date):
    # Wrong on purpose: February always has 28 days.
    month = int(date[5:7])
    day = int(date[8:10])
    lengths = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    return sum(lengths[:month - 1]) + day
