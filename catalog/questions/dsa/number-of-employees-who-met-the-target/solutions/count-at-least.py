def number_of_employees_who_met_target(hours, target):
    count = 0
    for h in hours:
        if h >= target:
            count += 1
    return count
