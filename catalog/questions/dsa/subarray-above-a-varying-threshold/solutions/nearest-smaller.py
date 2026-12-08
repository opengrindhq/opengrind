def valid_subarray_size(nums: list[int], threshold: int) -> int:
    n = len(nums)
    # left[i]: nearest position to the left holding a smaller value, or -1.
    # right[i]: nearest position to the right holding a value no larger than nums[i], or n.
    left = [-1] * n
    right = [n] * n
    stack: list[int] = []
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] >= x:
            right[stack.pop()] = i
        left[i] = stack[-1] if stack else -1
        stack.append(i)
    # Inside (left[i], right[i]) every value is at least nums[i], so nums[i] is the window's smallest value.
    for i in range(n):
        size = right[i] - left[i] - 1
        if nums[i] * size > threshold:
            return size
    return -1
