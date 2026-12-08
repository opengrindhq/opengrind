def product_except_self(nums: list[int]) -> list[int]:
    # Wrong on purpose: a single zero is assumed to zero out every answer.
    if 0 in nums:
        return [0] * len(nums)
    n = len(nums)
    answer = [1] * n
    running = 1
    for i in range(n):
        answer[i] = running
        running *= nums[i]
    running = 1
    for i in range(n - 1, -1, -1):
        answer[i] *= running
        running *= nums[i]
    return answer
