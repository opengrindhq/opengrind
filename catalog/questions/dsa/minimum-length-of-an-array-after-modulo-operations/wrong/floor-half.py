def min_final_length(nums: list[int]) -> int:
    # Wrong on purpose: rounds the pair count down, so an odd number of copies of the least value loses one.
    least = min(nums)
    if any(x % least for x in nums):
        return 1
    return nums.count(least) // 2
