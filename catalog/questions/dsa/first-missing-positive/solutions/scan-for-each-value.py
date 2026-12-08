def first_missing_positive(nums: list[int]) -> int:
    answer = 1
    while answer in nums:
        answer += 1
    return answer
