def reduction_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts exactly one move for every number above the smallest value.
    low = min(nums)
    moves = 0
    for x in nums:
        counted = 1 if x != low else 0
        moves += counted
    return moves
