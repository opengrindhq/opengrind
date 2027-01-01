def semi_ordered_permutation(nums: list[int]) -> int:
    n = len(nums)
    one_at = last_at = 0
    for i in range(n):
        if nums[i] == 1:
            one_at = i
        if nums[i] == n:
            last_at = i
    to_front = one_at  # the entries before the 1
    to_back = n - 1 - last_at  # the entries after the largest value
    moves = to_front + to_back
    if one_at > last_at:
        # The 1 passes the largest value on its way left, and that swap moves both.
        moves -= 1
    return moves
