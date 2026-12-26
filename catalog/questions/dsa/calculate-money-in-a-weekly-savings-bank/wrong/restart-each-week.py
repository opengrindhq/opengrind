def total_money(n: int) -> int:
    # Wrong on purpose: every week starts at 1 again instead of 1 higher than the week before.
    total = 0
    for day in range(n):
        place = day % 7
        amount = place + 1
        total += amount
    return total
