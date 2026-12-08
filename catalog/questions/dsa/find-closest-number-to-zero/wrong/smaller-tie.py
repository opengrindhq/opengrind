def find_closest_number(nums: list[int]) -> int:
    # Wrong on purpose: on a tie, keeps the smaller number.
    best = nums[0]
    for x in nums:
        if abs(x) < abs(best) or (abs(x) == abs(best) and x < best):
            best = x
    return best
