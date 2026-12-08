def build_array(nums: list[int]) -> list[int]:
    n = len(nums)
    ans = []
    for i in range(n):
        for j in range(n):
            if j == nums[i]:
                ans.append(nums[j])
                break
    return ans
