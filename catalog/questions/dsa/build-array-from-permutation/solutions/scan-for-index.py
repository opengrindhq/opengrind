def build_array(nums: list[int]) -> list[int]:
    n = len(nums)
    ans = []
    for i in range(n):
        named = nums[i]
        for j in range(n):
            if j == named:
                ans.append(nums[j])
                break
    return ans
