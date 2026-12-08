MONTH_LENGTHS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def day_number(date):
    month, day = int(date[:2]), int(date[3:])
    return sum(MONTH_LENGTHS[:month - 1]) + day


def count_days_together(arrive_alice, leave_alice, arrive_bob, leave_bob):
    first = max(day_number(arrive_alice), day_number(arrive_bob))
    last = min(day_number(leave_alice), day_number(leave_bob))
    return max(0, last - first + 1)
