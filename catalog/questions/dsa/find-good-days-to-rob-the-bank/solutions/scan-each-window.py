def good_days_to_rob_bank(security: list[int], time: int) -> list[int]:
    n = len(security)
    days = []
    for i in range(time, n - time):
        # Going back from day i: how many steps never rise, up to time of them.
        before = 0
        while before < time and security[i - before - 1] >= security[i - before]:
            before += 1
        # Going on from day i: how many steps never fall, up to time of them.
        after = 0
        while after < time and security[i + after] <= security[i + after + 1]:
            after += 1
        if before == time and after == time:
            days.append(i)
    return days
