def number_of_arithmetic_slices(nums: list[int]) -> int:
    total = 0
    run = 0  # how many arithmetic parts end at the current value
    for i in range(2, len(nums)):
        before = nums[i - 1] - nums[i - 2]
        gap = nums[i] - nums[i - 1]
        if gap == before:
            # Every part that ended at the previous value takes in this one, and the last three values are a new part.
            run += 1
            total += run
        else:
            run = 0
    return total
