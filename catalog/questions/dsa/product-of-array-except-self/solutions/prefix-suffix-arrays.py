def product_except_self(nums: list[int]) -> list[int]:
    n = len(nums)
    prefix = [1] * n
    suffix = [1] * n
    for i in range(1, n):
        j = i - 1
        prefix[i] = prefix[j] * nums[j]
    for i in range(n - 2, -1, -1):
        j = i + 1
        suffix[i] = suffix[j] * nums[j]
    answer = [1] * n
    for i in range(n):
        answer[i] = prefix[i] * suffix[i]
    return answer
