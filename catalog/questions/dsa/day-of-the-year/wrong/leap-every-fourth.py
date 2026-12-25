def day_of_year(date):
    # Wrong on purpose: every year that divides by 4 is taken as a leap year, so 1900 gets a February 29.
    year = int(date[0:4])
    month = int(date[5:7])
    day = int(date[8:10])
    leap = year % 4 == 0
    lengths = [31, 29 if leap else 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    total = day
    for m in range(month - 1):
        total += lengths[m]
    return total
