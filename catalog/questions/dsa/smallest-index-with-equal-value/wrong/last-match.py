def smallest_equal(nums: list[int]) -> int:
    answer = -1
    for i in range(len(nums)):
        if i % 10 == nums[i]:
            answer = i
    return answer
