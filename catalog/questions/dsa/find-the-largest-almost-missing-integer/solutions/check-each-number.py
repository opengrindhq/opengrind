def largest_integer(nums: list[int], k: int) -> int:
    best = -1
    for x in nums:
        # Look through every window for x. A window holding several copies still counts once.
        windows = 0
        for start in range(len(nums) - k + 1):
            if x in nums[start:start + k]:
                windows += 1
        if windows == 1 and x > best:
            best = x
    return best
