def largest_integer(nums: list[int], k: int) -> int:
    n = len(nums)
    if k == n:  # one window holds everything
        return max(nums)
    copies = {}
    for value in nums:
        copies[value] = copies.get(value, 0) + 1
    # With k = 1 every position is in one window. Otherwise only the two ends are.
    candidates = nums if k == 1 else [nums[0], nums[-1]]
    best = -1
    for x in candidates:
        if copies[x] == 1 and x > best:
            best = x
    return best
