def number_of_weeks(milestones):
    # Wrong on purpose: when the largest project is too big, it leaves out the extra week at the end.
    total = sum(milestones)
    largest = max(milestones)
    rest = total - largest
    if largest > rest + 1:
        return 2 * rest
    return total
