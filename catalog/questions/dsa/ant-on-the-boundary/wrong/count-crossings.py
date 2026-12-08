def return_to_boundary_count(nums: list[int]) -> int:
    # Wrong on purpose: also counts moves that jump over the boundary.
    position = 0
    count = 0
    for step in nums:
        new_position = position + step
        if new_position == 0 or position * new_position < 0:
            count += 1
        position = new_position
    return count
