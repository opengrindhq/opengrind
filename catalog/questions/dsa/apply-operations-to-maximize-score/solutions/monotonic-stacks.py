def prime_scores(values):
    top = max(values)
    omega = [0] * (top + 1)
    for p in range(2, top + 1):
        if omega[p] == 0:
            for m in range(p, top + 1, p):
                omega[m] += 1
    return [omega[v] for v in values]


def maximum_score(nums, k):
    MOD = 10**9 + 7
    n = len(nums)
    score = prime_scores(nums)

    # left[i]: nearest index to the left with a score at least as high, or -1.
    left = [-1] * n
    stack = []
    for i in range(n):
        while stack and score[stack[-1]] < score[i]:
            stack.pop()
        before = stack[-1] if stack else -1
        left[i] = before
        stack.append(i)

    # right[i]: nearest index to the right with a strictly higher score, or n.
    right = [n] * n
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and score[stack[-1]] <= score[i]:
            stack.pop()
        after = stack[-1] if stack else n
        right[i] = after
        stack.append(i)

    result = 1
    remaining = k
    for i in sorted(range(n), key=lambda j: -nums[j]):
        if remaining == 0:
            break
        blocks = (i - left[i]) * (right[i] - i)
        take = min(remaining, blocks)
        result = result * pow(nums[i], take, MOD) % MOD
        remaining -= take
    return result
