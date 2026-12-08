def day_of_the_week(day: int, month: int, year: int) -> str:
    # Wrong on purpose: forgets to step back a year for January and February.
    names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]
    offsets = [0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4]
    index = (year + year // 4 - year // 100 + year // 400 + offsets[month - 1] + day) % 7
    return names[index]
