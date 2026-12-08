def longest_arith_seq_length(nums: list[int]) -> int:
    # Wrong on purpose: fixes the step from the first two numbers, then keeps every match.
    step = nums[1] - nums[0]
    last = nums[1]
    length = 2
    for x in nums[2:]:
        if x == last + step:
            length += 1
            last = x
    return length
