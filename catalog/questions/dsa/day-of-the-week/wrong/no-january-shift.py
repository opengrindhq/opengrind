def day_of_the_week(day: int, month: int, year: int) -> str:
    # Wrong on purpose: keeps the year as it is for January and February.
    names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]
    offsets = [0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4]
    leap_days = year // 4 - year // 100 + year // 400
    total = year + leap_days + offsets[month - 1] + day
    return names[total % 7]
