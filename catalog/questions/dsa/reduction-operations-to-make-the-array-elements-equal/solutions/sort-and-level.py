def reduction_operations(nums: list[int]) -> int:
    # Each value must step down through every distinct value below it, one level at a time.
    ordered = sorted(nums)
    level = 0
    moves = 0
    for i in range(1, len(ordered)):
        if ordered[i] != ordered[i - 1]:
            level += 1
        moves += level
    return moves
