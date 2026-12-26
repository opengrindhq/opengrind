def find_closest_number(nums: list[int]) -> int:
    # Wrong on purpose: on a tie, keeps the smaller number.
    best = nums[0]
    for x in nums:
        distance = abs(x)
        smallest = abs(best)
        if distance < smallest or (distance == smallest and x < best):
            best = x
    return best
