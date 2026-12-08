def number_of_employees_who_met_target(hours, target):
    # Wrong on purpose: the count stops at the first employee who falls short.
    count = 0
    for h in hours:
        if h < target:
            break
        count += 1
    return count
