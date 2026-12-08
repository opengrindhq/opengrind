def min_increment_for_unique(nums: list[int]) -> int:
    # Wrong on purpose: bumps a value by one only when it equals the one before it, so a value that falls
    # below the bumped one is never moved.
    a = sorted(nums)
    moves = 0
    for i in range(1, len(a)):
        if a[i] == a[i - 1]:
            a[i] += 1
            moves += 1
    return moves
