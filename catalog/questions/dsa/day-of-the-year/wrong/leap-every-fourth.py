def day_of_year(date):
    # Wrong on purpose: every year divisible by 4 is taken as a leap year, so 1900 gets a February 29.
    year = int(date[0:4])
    month = int(date[5:7])
    day = int(date[8:10])
    leap = year % 4 == 0
    lengths = [31, 29 if leap else 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    return sum(lengths[:month - 1]) + day
