def valid_subarray_size(nums: list[int], threshold: int) -> int:
    # Wrong on purpose: each element's subarray is only measured back to the left, never out to the right.
    n = len(nums)
    left = [-1] * n
    stack: list[int] = []
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] >= x:
            stack.pop()
        left[i] = stack[-1] if stack else -1
        stack.append(i)
    for low in range(n):
        value = nums[low]
        start = left[low] + 1
        size = low - start + 1
        product = value * size
        if product > threshold:
            return size
    return -1
