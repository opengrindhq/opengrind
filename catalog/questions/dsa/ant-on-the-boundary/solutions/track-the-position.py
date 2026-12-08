def return_to_boundary_count(nums: list[int]) -> int:
    position = 0
    count = 0
    for step in nums:
        position += step
        if position == 0:
            count += 1
    return count
