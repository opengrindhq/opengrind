def good_days_to_rob_bank(security: list[int], time: int) -> list[int]:
    # Wrong on purpose: only the days before are checked; the days after are never looked at.
    n = len(security)
    falling = [0] * n
    for i in range(1, n):
        if security[i - 1] >= security[i]:
            falling[i] = falling[i - 1] + 1
    return [i for i in range(n) if falling[i] >= time]
