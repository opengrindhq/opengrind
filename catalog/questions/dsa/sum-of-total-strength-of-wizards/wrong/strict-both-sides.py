MOD = 10**9 + 7


def total_strength(strength: list[int]) -> int:
    # Wrong on purpose: both neighbours are taken as strictly weaker, so a run holding two equal
    # weakest wizards is counted once for each of them.
    n = len(strength)
    pre = [0] * (n + 1)
    for k, x in enumerate(strength):
        pre[k + 1] = (pre[k] + x) % MOD
    pp = [0] * (n + 2)
    for k in range(n + 1):
        pp[k + 1] = (pp[k] + pre[k]) % MOD
    left, right = [-1] * n, [n] * n
    stack = []
    for i, x in enumerate(strength):
        while stack and strength[stack[-1]] >= x:
            stack.pop()
        left[i] = stack[-1] if stack else -1
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        x = strength[i]
        while stack and strength[stack[-1]] >= x:
            stack.pop()
        right[i] = stack[-1] if stack else n
        stack.append(i)
    total = 0
    for i, x in enumerate(strength):
        l, r = left[i], right[i]
        ends = (pp[r + 1] - pp[i + 1]) % MOD
        starts = (pp[i + 1] - pp[l + 1]) % MOD
        spread = ((i - l) * ends - (r - i) * starts) % MOD
        total = (total + x * spread) % MOD
    return total
