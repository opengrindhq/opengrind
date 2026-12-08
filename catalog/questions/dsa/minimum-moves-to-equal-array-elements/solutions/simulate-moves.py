def min_moves(nums: list[int]) -> int:
    # Play the moves one at a time: leave out a largest element and add 1 to all the others.
    nums = list(nums)
    moves = 0
    while min(nums) != max(nums):
        skip = nums.index(max(nums))
        for i in range(len(nums)):
            if i != skip:
                nums[i] += 1
        moves += 1
    return moves
