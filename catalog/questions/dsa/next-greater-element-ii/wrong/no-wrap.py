def next_greater_elements(nums: list[int]) -> list[int]:
    # Wrong on purpose: searches forward inside the list and never wraps around to the start.
    n = len(nums)
    result = []
    for i in range(n):
        answer = -1
        for j in range(i + 1, n):
            if nums[j] > nums[i]:
                answer = nums[j]
                break
        result.append(answer)
    return result
