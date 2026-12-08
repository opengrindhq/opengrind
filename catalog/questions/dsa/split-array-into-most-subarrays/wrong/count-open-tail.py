def max_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: the unfinished tail is counted as a piece of its own.
    count = 0
    current = -1
    open_piece = False
    for x in nums:
        current &= x
        open_piece = True
        if current == 0:
            count += 1
            current = -1
            open_piece = False
    return count + (1 if open_piece else 0)
