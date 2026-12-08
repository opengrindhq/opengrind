def first_missing_positive(nums: list[int]) -> int:
    nums.sort()
    answer = 1
    for x in nums:
        if x == answer:
            answer += 1
        elif x > answer:
            break
    return answer
