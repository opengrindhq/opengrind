def number_of_arithmetic_slices(nums: list[int]) -> int:
    # ways[i] maps each step to how many runs of two or more values end at position i with that step.
    ways: list[dict[int, int]] = [{} for _ in nums]
    total = 0
    for i in range(len(nums)):
        for j in range(i):
            step = nums[i] - nums[j]
            extend = ways[j].get(step, 0)  # runs ending at j that nums[i] can join
            total += extend  # each now has three or more values
            kept = ways[i].get(step, 0)  # an equal value earlier may have given this step already
            count = kept + extend + 1  # the 1 is the pair (j, i), a new run of two
            ways[i][step] = count
    return total
