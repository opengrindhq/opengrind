def find_minimum(nums: list[int]) -> int:
    answer = nums[0]
    for i in range(len(nums)):
        # Move j along until it meets a value smaller than nums[i], or runs off the end.
        j = 0
        while j < len(nums) and nums[j] >= nums[i]:
            j += 1
        if j == len(nums):  # nothing is smaller than nums[i]
            answer = nums[i]
            break
    return answer
