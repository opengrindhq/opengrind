def get_concatenation(nums: list[int]) -> list[int]:
    n = len(nums)
    ans = [0] * (2 * n)
    for i in range(n):
        j = i + n
        ans[i] = nums[i]
        ans[j] = nums[i]
    return ans
