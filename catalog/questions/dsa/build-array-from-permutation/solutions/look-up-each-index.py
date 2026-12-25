def build_array(nums: list[int]) -> list[int]:
    ans = []
    for i in range(len(nums)):
        named = nums[i]
        ans.append(nums[named])
    return ans
