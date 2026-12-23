def connect_sticks(sticks):
    pile = list(sticks)
    total = 0
    while len(pile) > 1:
        ordered = sorted(pile)  # the whole pile again, shortest first
        shorter = ordered[0]
        longer = ordered[1]
        joined = shorter + longer
        total += joined
        pile = ordered[2:] + [joined]
    return total
