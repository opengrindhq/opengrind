def count_bowl_subarrays(nums: list[int]) -> int:
    n = len(nums)
    prev_taller = [-1] * n
    next_taller = [n] * n
    stack = []
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] < x:
            next_taller[stack.pop()] = i
        prev_taller[i] = stack[-1] if stack else -1
        stack.append(i)
    count = 0
    for m in range(n):
        if prev_taller[m] >= 0 and next_taller[m] < n:
            count += 1
    return count
