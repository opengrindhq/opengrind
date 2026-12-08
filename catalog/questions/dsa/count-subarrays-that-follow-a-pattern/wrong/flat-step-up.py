def count_matching_subarrays(nums: list[int], pattern: list[int]) -> int:
    # Wrong on purpose: a flat step is accepted where the pattern asks for an increase.
    m = len(pattern)
    count = 0
    for start in range(len(nums) - m):
        matches = True
        for k in range(m):
            a, b = nums[start + k], nums[start + k + 1]
            p = pattern[k]
            if (p == 1 and b < a) or (p == 0 and b != a) or (p == -1 and not b < a):
                matches = False
                break
        if matches:
            count += 1
    return count
