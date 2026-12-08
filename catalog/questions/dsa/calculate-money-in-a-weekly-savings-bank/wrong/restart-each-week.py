def total_money(n: int) -> int:
    # Wrong on purpose: every week climbs from 1 again instead of starting one higher.
    total = 0
    for day in range(n):
        place = day % 7
        total += place + 1
    return total
