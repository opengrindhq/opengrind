def min_hours(distance: int, battery: int) -> int:
    # Wrong on purpose: the drop keeps growing across charges, as if a charge did not end the run.
    hours = 0
    miles = 0
    drop = 0
    while miles < distance:
        if battery >= drop:
            battery -= drop
            drop += 1
            miles += 1
        else:
            battery += 1
        hours += 1
    return hours
