def count_non_decreasing_subarrays(nums, k):
    n = len(nums)
    # next_greater[i]: first index after i holding a larger value (n if there is none).
    next_greater = [n] * n
    stack = []
    for i, value in enumerate(nums):
        while stack and nums[stack[-1]] < value:
            next_greater[stack.pop()] = i
        stack.append(i)
    # chain[i]: the cost of the running highs from i to the end, one run per next larger value.
    chain = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        chain[i] = nums[i] * (next_greater[i] - i) + chain[next_greater[i]]
    prefix = [0] * (n + 1)
    for i, value in enumerate(nums):
        prefix[i + 1] = prefix[i] + value

    total = 0
    left = 0
    window = []  # indices with decreasing values; the first live one is the highest in the window
    head = 0
    for right in range(n):
        while len(window) > head and nums[window[-1]] < nums[right]:
            window.pop()
        window.append(right)
        while True:
            while window[head] < left:
                head += 1
            peak = window[head]
            highs = chain[left] - chain[peak] + nums[peak] * (right - peak + 1)
            cost = highs - (prefix[right + 1] - prefix[left])
            if cost <= k:
                break
            left += 1
        total += right - left + 1
    return total
