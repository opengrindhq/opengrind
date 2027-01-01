def return_to_boundary_count(nums: list[int]) -> int:
    count = 0
    for made in range(1, len(nums) + 1):
        position = 0
        # Walk the first `made` moves again from the boundary.
        for i in range(made):
            position += nums[i]
        if position == 0:
            count += 1
    return count
