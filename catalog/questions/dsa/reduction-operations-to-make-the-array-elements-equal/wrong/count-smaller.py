def reduction_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts every smaller number, repeats included, instead of each different value once.
    moves = 0
    for x in nums:
        smaller = sum(1 for v in nums if v < x)
        moves += smaller
    return moves
