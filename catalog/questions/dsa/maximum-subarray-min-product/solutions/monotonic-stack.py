def max_sum_min_product(nums: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    # prefix[p]: the sum of every value before position p.
    prefix = [0] * (n + 1)
    for p in range(n):
        prefix[p + 1] = prefix[p] + nums[p]

    # left[i] and right[i]: how far nums[i] stretches each way before a smaller value stops it.
    left = [0] * n
    right = [0] * n
    stack: list[int] = []
    for i in range(n):
        value = nums[i]
        while stack and nums[stack[-1]] >= value:
            stack.pop()
        before = stack[-1] if stack else -1
        stack.append(i)
        first = before + 1
        left[i] = first

    stack = []
    for i in range(n - 1, -1, -1):
        value = nums[i]
        while stack and nums[stack[-1]] >= value:
            stack.pop()
        after = stack[-1] if stack else n
        stack.append(i)
        last = after - 1
        right[i] = last

    best = 0
    for k in range(n):
        value = nums[k]
        start = left[k]
        end = right[k]
        through = prefix[end + 1]
        earlier = prefix[start]
        total = through - earlier
        product = value * total
        best = max(best, product)
    return best % MOD
