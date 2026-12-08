def zero_filled_subarray(nums: list[int]) -> int:
    n = len(nums)
    ans = 0
    for i in range(n):
        for j in range(i, n):
            if nums[j] == 0:
                ans += 1
            else:
                break
    return ans
