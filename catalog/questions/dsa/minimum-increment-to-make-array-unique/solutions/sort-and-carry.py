def min_increment_for_unique(nums: list[int]) -> int:
    values = sorted(nums)
    moves = 0
    last = -1
    for x in values:
        # Take the lowest spot that is at least x and above the spot the previous value took.
        slot = max(x, last + 1)
        distance = slot - x
        moves += distance
        last = slot
    return moves
