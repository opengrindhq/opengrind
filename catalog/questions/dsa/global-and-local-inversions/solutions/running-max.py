def is_ideal_permutation(nums):
    largest_so_far = -1
    for i in range(len(nums) - 2):
        largest_so_far = max(largest_so_far, nums[i])
        later = nums[i + 2]
        # Every value up to i is at least two places before `later`, so a bigger one there is
        # out of order with it and is not its neighbour.
        if largest_so_far > later:
            return False
    return True
