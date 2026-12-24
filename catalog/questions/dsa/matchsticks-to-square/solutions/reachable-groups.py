def makesquare(matchsticks: list[int]) -> bool:
    total = sum(matchsticks)
    if total % 4:
        return False
    side = total // 4
    n = len(matchsticks)
    full = 1 << n
    # sums[group] is the total length of the sticks in the group.
    sums = [0] * full
    for group in range(1, full):
        sums[group] = sums[group & (group - 1)] + matchsticks[(group & -group).bit_length() - 1]
    # reach[group]: these sticks can be laid on the sides in some order, none overfilled.
    reach = [False] * full
    reach[0] = True
    for group in range(full):
        if not reach[group]:
            continue
        filled = sums[group] % side  # what the current side holds
        room = side - filled
        for i in range(n):
            bit = 1 << i
            if not group & bit and matchsticks[i] <= room:
                reach[group | bit] = True
    return reach[full - 1]
