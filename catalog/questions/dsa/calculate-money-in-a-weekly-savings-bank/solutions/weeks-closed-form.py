def total_money(n: int) -> int:
    weeks, days = divmod(n, 7)
    # Week 1 puts in 28. Each later full week puts in 7 more than the one before it.
    base = 28 * weeks
    extra = 7 * weeks * (weeks - 1) // 2
    full = extra + base
    # Leftover day 1 puts in weeks + 1. Each later one puts in 1 more than the day before it.
    flat = days * (weeks + 1)
    climb = days * (days - 1) // 2
    partial = flat + climb
    return full + partial
