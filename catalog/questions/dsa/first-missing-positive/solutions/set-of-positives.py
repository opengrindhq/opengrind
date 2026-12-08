def first_missing_positive(nums: list[int]) -> int:
    seen = {x for x in nums if x > 0}
    answer = 1
    while answer in seen:
        answer += 1
    return answer
