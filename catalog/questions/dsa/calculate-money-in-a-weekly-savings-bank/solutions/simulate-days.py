def total_money(n: int) -> int:
    total = 0
    for day in range(n):
        week, place = divmod(day, 7)
        total += week + place + 1
    return total
