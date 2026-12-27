MOD = 10**9 + 7


def total_strength(strength: list[int]) -> int:
    n = len(strength)
    # pre[k] is the sum of the first k strengths. pp[k] is the sum of pre[0] through pre[k - 1].
    pre = [0] * (n + 1)
    for k in range(n):
        pre[k + 1] = (pre[k] + strength[k]) % MOD
    pp = [0] * (n + 2)
    for j in range(n + 1):
        pp[j + 1] = (pp[j] + pre[j]) % MOD

    # left[i]: the nearest strictly weaker wizard on the left, or -1.
    # right[i]: the nearest weaker or equal wizard on the right, or n. Ties stop one side only,
    # so a run with two equal weakest wizards belongs to the rightmost of them.
    left, right = [-1] * n, [n] * n
    stack = []
    for i in range(n):
        while stack and strength[stack[-1]] >= strength[i]:
            closed = stack.pop()
            right[closed] = i
        left[i] = stack[-1] if stack else -1
        stack.append(i)

    total = 0
    for w in range(n):
        before, after = left[w], right[w]
        starts = w - before
        ends = after - w
        # A run from a to b has the sum pre[b + 1] - pre[a]. Wizard w owns every run with
        # before < a <= w <= b < after, so each end counts once per start, and each start once per end.
        end_sum = (pp[after + 1] - pp[w + 1]) % MOD
        start_sum = (pp[w + 1] - pp[before + 1]) % MOD
        block_sum = (starts * end_sum - ends * start_sum) % MOD
        added = strength[w] * block_sum % MOD
        total = (total + added) % MOD
    return total
