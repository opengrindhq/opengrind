def min_days(day1: list[int], day2: list[int]) -> int:
    # Wrong on purpose: sort by day1 only, leaving ties in input order.
    order = sorted(range(len(day1)), key=lambda i: day1[i])
    prev = 0
    for i in order:
        prev = day2[i] if day2[i] >= prev else day1[i]
    return prev
