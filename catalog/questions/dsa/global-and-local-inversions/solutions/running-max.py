def is_ideal_permutation(nums):
    largest_so_far = -1
    for i in range(len(nums) - 2):
        largest_so_far = max(largest_so_far, nums[i])
        # A value two or more places before this one that is bigger means a non-neighbour inversion.
        if largest_so_far > nums[i + 2]:
            return False
    return True
