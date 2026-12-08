def under_budget(hours: list[int], budget: int, hourly_rate: int) -> bool:
    doubled_pay = 0
    for worked in hours:
        regular = min(worked, 40)
        overtime = max(worked - 40, 0)
        # Pay is doubled so the 1.5 times hours stay whole numbers.
        doubled_pay += hourly_rate * (2 * regular + 3 * overtime)
    return doubled_pay < 2 * budget
