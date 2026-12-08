def second_greater_element(nums: list[int]) -> list[int]:
    # Wrong on purpose: treats the second larger value as the next larger value after the first one.
    n = len(nums)
    nxt = [-1] * n
    stack = []
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] < x:
            nxt[stack.pop()] = i
        stack.append(i)
    answer = []
    for i in range(n):
        j = nxt[i]
        answer.append(nums[nxt[j]] if j != -1 and nxt[j] != -1 else -1)
    return answer
