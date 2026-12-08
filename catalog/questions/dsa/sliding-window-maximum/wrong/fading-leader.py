from collections import deque


def max_sliding_window(nums, k):
    # Wrong on purpose: the front is never dropped, so a number that has left the window is still reported.
    window = deque()
    result = []
    for i, value in enumerate(nums):
        while window and nums[window[-1]] <= value:
            window.pop()
        window.append(i)
        if i >= k - 1:
            result.append(nums[window[0]])
    return result
