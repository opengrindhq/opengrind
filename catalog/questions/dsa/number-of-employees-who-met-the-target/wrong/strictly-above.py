def number_of_employees_who_met_target(hours, target):
    # Wrong on purpose: an employee who worked exactly the target is not counted.
    count = 0
    for h in hours:
        if h > target:
            count += 1
    return count
