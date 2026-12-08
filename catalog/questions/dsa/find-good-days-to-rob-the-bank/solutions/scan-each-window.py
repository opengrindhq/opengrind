def good_days_to_rob_bank(security: list[int], time: int) -> list[int]:
    n = len(security)
    days = []
    for i in range(time, n - time):
        before_ok = all(security[j - 1] >= security[j] for j in range(i - time + 1, i + 1))
        if before_ok and all(security[j] <= security[j + 1] for j in range(i, i + time)):
            days.append(i)
    return days
