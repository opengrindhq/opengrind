def min_hours(distance: int, battery: int) -> int:
    # Wrong on purpose: always walk while the battery can pay, and charge only when it can't.
    plan = []
    miles = 0
    run = 0
    while miles < distance:
        drop = run
        if drop <= battery:
            plan.append(str(drop))
            battery -= drop
            run += 1
            miles += 1
        else:
            plan.append("+1")
            battery += 1
            run = 0
        hours = len(plan)
    return hours
