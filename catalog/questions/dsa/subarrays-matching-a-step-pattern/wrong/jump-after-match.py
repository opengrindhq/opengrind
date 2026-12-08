def count_matching_subarrays(nums: list[int], pattern: list[int]) -> int:
    # Wrong on purpose: after a match, the scan jumps past the whole matched subarray, so overlapping matches are lost.
    m = len(pattern)
    count = 0
    start = 0
    while start + m < len(nums):
        matches = True
        for k in range(m):
            a, b = nums[start + k], nums[start + k + 1]
            if (b > a) - (b < a) != pattern[k]:
                matches = False
                break
        if matches:
            count += 1
            start += m + 1
        else:
            start += 1
    return count
