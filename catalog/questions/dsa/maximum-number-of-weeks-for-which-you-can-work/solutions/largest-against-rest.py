def number_of_weeks(milestones):
    total = sum(milestones)
    largest = max(milestones)
    rest = total - largest
    # The largest project gets at most rest + 1 weeks, since each of its weeks is split by a week on another project.
    return min(total, 2 * rest + 1)
