def zero_filled_subarray(nums: list[int]) -> int:
    n = len(nums)
    ans = 0
    for i in range(n):
        found = 0
        for j in range(i, n):
            if nums[j] != 0:
                break
            found += 1
        ans += found
    return ans
