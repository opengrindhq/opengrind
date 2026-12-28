def number_of_weeks(milestones):
    left = list(milestones)
    last = -1
    weeks = 0
    while True:
        # Among the projects not worked on last week, pick the one with the most milestones left.
        pick = -1
        for i, count in enumerate(left):
            if i != last and count > 0 and (pick < 0 or count > left[pick]):
                pick = i
        if pick < 0:
            break
        left[pick] -= 1
        last = pick
        weeks += 1
    return weeks
