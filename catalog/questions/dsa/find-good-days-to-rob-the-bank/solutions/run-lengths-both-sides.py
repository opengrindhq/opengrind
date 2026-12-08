def good_days_to_rob_bank(security: list[int], time: int) -> list[int]:
    n = len(security)
    # falling[i]: how many steps ending at day i never rise.
    falling = [0] * n
    for i in range(1, n):
        if security[i - 1] >= security[i]:
            falling[i] = falling[i - 1] + 1
    # rising[i]: how many steps starting at day i never fall.
    rising = [0] * n
    for i in range(n - 2, -1, -1):
        if security[i] <= security[i + 1]:
            rising[i] = rising[i + 1] + 1
    return [i for i in range(n) if falling[i] >= time and rising[i] >= time]
