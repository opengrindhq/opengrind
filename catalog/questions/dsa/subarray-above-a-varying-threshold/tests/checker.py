from collections import deque


def check(args, expected, actual):
    # Several lengths can be right, so the actual length only has to describe a good subarray.
    # -1 is right exactly when the expected answer is -1.
    nums, threshold = args["nums"], args["threshold"]
    if actual == -1 or expected == -1:
        return actual == expected
    size = actual
    if not 1 <= size <= len(nums):
        return False
    # Sliding window minimum: the front of the deque is the smallest value in the current window.
    window = deque()
    for i, x in enumerate(nums):
        while window and nums[window[-1]] >= x:
            window.pop()
        window.append(i)
        if window[0] <= i - size:
            window.popleft()
        if i >= size - 1 and nums[window[0]] * size > threshold:
            return True
    return False
