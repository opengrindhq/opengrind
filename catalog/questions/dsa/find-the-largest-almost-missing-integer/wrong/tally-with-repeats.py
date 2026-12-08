def largest_integer(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts every copy, so a number that repeats inside one window gets a tally of two.
    tally = {}
    for start in range(len(nums) - k + 1):
        for x in nums[start:start + k]:
            tally[x] = tally.get(x, 0) + 1
    return max((x for x, count in tally.items() if count == 1), default=-1)
