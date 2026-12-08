from collections import deque


def max_sliding_window(nums, k):
    # Wrong on purpose: the front is dropped one step late, so it can still count after it has left the window.
    window = deque()
    result = []
    for i, value in enumerate(nums):
        if window and window[0] < i - k:
            window.popleft()
        while window and nums[window[-1]] <= value:
            window.pop()
        window.append(i)
        if i >= k - 1:
            result.append(nums[window[0]])
    return result
