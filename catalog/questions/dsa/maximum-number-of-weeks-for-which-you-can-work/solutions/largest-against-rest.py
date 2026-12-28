def number_of_weeks(milestones):
    total = 0
    largest = 0
    for i, count in enumerate(milestones):
        total += count
        largest = max(largest, count)
    rest = total - largest
    # Two weeks on the largest project need a week on another one between them,
    # so it gets at most rest + 1 weeks, next to the rest weeks of the others.
    most_apart = 2 * rest + 1
    weeks = min(total, most_apart)
    return weeks
