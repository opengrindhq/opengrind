def total_money(n: int) -> int:
    total = 0
    for day in range(n):
        # How many weeks came before this day, and how many days before it in its own week.
        week, place = divmod(day, 7)
        amount = week + place + 1
        total += amount
    return total
