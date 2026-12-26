def prime_scores(values):
    # Wrong on purpose: counts every prime factor with repeats, so 8 has three.
    top = max(values)
    spf = list(range(top + 1))
    for p in range(2, int(top ** 0.5) + 1):
        if spf[p] == p:
            for m in range(p * p, top + 1, p):
                if spf[m] == m:
                    spf[m] = p

    def big_omega(v):
        count = 0
        while v > 1:
            v //= spf[v]
            count += 1
        return count

    return [big_omega(v) for v in values]


def maximum_score(nums, k):
    MOD = 10**9 + 7
    n = len(nums)
    score = prime_scores(nums)

    left = [-1] * n
    stack = []
    for i in range(n):
        while stack and score[stack[-1]] < score[i]:
            stack.pop()
        before = stack[-1] if stack else -1
        left[i] = before
        stack.append(i)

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
