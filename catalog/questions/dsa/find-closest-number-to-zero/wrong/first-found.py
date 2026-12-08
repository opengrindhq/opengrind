def find_closest_number(nums: list[int]) -> int:
    # Wrong on purpose: on a tie, keeps whichever number came first.
    best = nums[0]
    for x in nums:
        if abs(x) < abs(best):
            best = x
    return best
