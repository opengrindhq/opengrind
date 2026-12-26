def reduction_operations(nums: list[int]) -> int:
    # Make the moves exactly as the statement describes, one at a time.
    nums = list(nums)
    moves = 0
    while True:
        largest = max(nums)
        smallest = min(nums)
        if smallest == largest:
            return moves
        i = nums.index(largest)
        next_value = max(v for v in nums if v < largest)
        nums[i] = next_value
        moves += 1
