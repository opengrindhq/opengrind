def min_max_subarray_sum(nums: list[int], k: int) -> int:
    n = len(nums)
    K = k - 1

    def tri(m):
        # Pairs (x, y) with x, y >= 0 and x + y <= m.
        return (m + 1) * (m + 2) // 2 if m >= 0 else 0

    def extent(is_max):
        # For each position: how far its range reaches left (L) and right (R) before a value that would take over.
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
            # The left end sits in A places and the right end in B places; x + y <= K keeps the part within k elements.
            A, B = i - L[i], R[i] - i
            cnt = tri(K) - tri(K - A) - tri(K - B) + tri(K - A - B)
            total += nums[i] * cnt
    return total
