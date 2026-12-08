from collections import deque


def max_sliding_window(nums, k):
    window = deque()  # indices, with their values decreasing from front to back
    result = []
    for i, value in enumerate(nums):
        if window and window[0] <= i - k:
            window.popleft()
        while window and nums[window[-1]] <= value:
            window.pop()
        window.append(i)
        if i >= k - 1:
            result.append(nums[window[0]])
    return result
