def semi_ordered_permutation(nums):
    n = len(nums)
    one_at = nums.index(1)
    last_at = nums.index(n)
    moves = one_at + (n - 1 - last_at)
    if one_at > last_at:
        # The 1 passes the largest value on its way left, and that swap moves both.
        moves -= 1
    return moves
