def smallest_equal(nums: list[int]) -> int:
    answer = -1
    for i, value in enumerate(nums):
        remainder = i % 10
        if remainder == value:
            answer = i
    return answer
