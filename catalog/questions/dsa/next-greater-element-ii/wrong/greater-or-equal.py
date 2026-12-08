def next_greater_elements(nums: list[int]) -> list[int]:
    # Wrong on purpose: an equal value counts as an answer.
    n = len(nums)
    result = []
    for i in range(n):
        answer = -1
        for step in range(1, n):
            value = nums[(i + step) % n]
            if value >= nums[i]:
                answer = value
                break
        result.append(answer)
    return result
