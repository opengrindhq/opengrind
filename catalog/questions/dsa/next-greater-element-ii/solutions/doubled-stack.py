def next_greater_elements(nums: list[int]) -> list[int]:
    n = len(nums)
    result = [-1] * n
    waiting: list[int] = []  # positions still waiting for a larger value; the smallest value is on top
    for step in range(2 * n):
        i = step % n  # the second walk reads the same positions again
        value = nums[i]
        while waiting and nums[waiting[-1]] < value:
            j = waiting.pop()
            result[j] = value
        if step < n:
            waiting.append(i)
    return result
