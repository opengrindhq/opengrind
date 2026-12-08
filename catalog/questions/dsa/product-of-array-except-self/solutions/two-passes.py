def product_except_self(nums: list[int]) -> list[int]:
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
