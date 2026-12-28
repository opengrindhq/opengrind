def valid_subarray_size(nums: list[int], threshold: int) -> int:
    n = len(nums)
    stack: list[int] = []  # positions still waiting for their right stop
    # left[i]: nearest position to the left holding a smaller value, or -1.
    # right[i]: nearest position to the right holding a value no larger than nums[i], or n.
    left, right = [-1] * n, [n] * n
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] >= x:
            done = stack.pop()
            right[done] = i
        below = stack[-1] if stack else -1
        stack.append(i)
        left[i] = below
    # Between its two stops every value is at least nums[low], so nums[low] is the smallest value there.
    for low in range(n):
        start = left[low] + 1
        end = right[low] - 1
        size = end - start + 1
        product = nums[low] * size
        if product > threshold:
            return size
    return -1
