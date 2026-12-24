def min_moves(nums: list[int]) -> int:
    # Play the moves one at a time: leave out a largest element and add 1 to all the others.
    nums = list(nums)
    moves = 0
    lowest = min(nums)
    gaps = [x - lowest for x in nums]  # how far each element is above the smallest
    while max(gaps) > 0:
        skip = gaps.index(max(gaps))
        for i in range(len(nums)):
            if i != skip:
                nums[i] += 1
        moves += 1
        lowest = min(nums)
        gaps = [x - lowest for x in nums]
    return moves
