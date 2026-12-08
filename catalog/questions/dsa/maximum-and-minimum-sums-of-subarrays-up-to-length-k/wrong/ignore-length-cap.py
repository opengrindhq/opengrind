def min_max_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts every subarray for its largest and smallest value, ignoring the length limit.
    n = len(nums)

    def extent(is_max):
        L, R = [-1] * n, [n] * n
        stack = []
        for i in range(n):
            while stack and (nums[stack[-1]] < nums[i] if is_max else nums[stack[-1]] > nums[i]):
                stack.pop()
            L[i] = stack[-1] if stack else -1
            stack.append(i)
        stack = []
        for i in range(n - 1, -1, -1):
            while stack and (nums[stack[-1]] <= nums[i] if is_max else nums[stack[-1]] >= nums[i]):
                stack.pop()
            R[i] = stack[-1] if stack else n
            stack.append(i)
        return L, R

    total = 0
    for is_max in (True, False):
        L, R = extent(is_max)
        for i in range(n):
            total += nums[i] * (i - L[i]) * (R[i] - i)
    return total
