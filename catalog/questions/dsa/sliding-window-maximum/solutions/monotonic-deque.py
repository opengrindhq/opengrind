from collections import deque


def max_sliding_window(nums, k):
    window = deque()  # positions still waiting, their values decreasing from front to back
    result = []
    for i, value in enumerate(nums):
        start = max(0, i - k + 1)  # the window is start..i
        if window and window[0] < start:
            expired = window.popleft()  # it has left the window
        while window and nums[window[-1]] <= value:
            beaten = window.pop()  # no larger than value, and it leaves sooner
        window.append(i)
        if i >= k - 1:
            result.append(largest := nums[window[0]])  # the front
    return result
