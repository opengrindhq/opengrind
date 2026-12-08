def next_greater_elements(nums: list[int]) -> list[int]:
    n = len(nums)
    result = [-1] * n
    waiting: list[int] = []  # positions still waiting for a larger value
    for step in range(2 * n):
        i = step % n
        while waiting and nums[waiting[-1]] < nums[i]:
            result[waiting.pop()] = nums[i]
        if step < n:
            waiting.append(i)
    return result
