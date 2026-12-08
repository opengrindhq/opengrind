MOD = 10**9 + 7


def total_strength(strength: list[int]) -> int:
    n = len(strength)
    # pre[k] is the sum of the first k strengths; pp[k] is the sum of pre[0] through pre[k - 1].
    pre = [0] * (n + 1)
    for k, x in enumerate(strength):
        pre[k + 1] = (pre[k] + x) % MOD
    pp = [0] * (n + 2)
    for k in range(n + 1):
        pp[k + 1] = (pp[k] + pre[k]) % MOD

    # left[i]: the nearest wizard to the left that is strictly weaker, or -1.
    # right[i]: the nearest wizard to the right that is weaker or equal, or n. Ties on one side only,
    # so a run with two equal weakest wizards is counted once, at the rightmost of them.
    left, right = [-1] * n, [n] * n
    stack = []
    for i, x in enumerate(strength):
        while stack and strength[stack[-1]] >= x:
            right[stack.pop()] = i
        left[i] = stack[-1] if stack else -1
        stack.append(i)

    total = 0
    for i, x in enumerate(strength):
        l, r = left[i], right[i]
        count_left = i - l
        count_right = r - i
        ends = (pp[r + 1] - pp[i + 1]) % MOD
        starts = (pp[i + 1] - pp[l + 1]) % MOD
        # Every run [a, b] with l < a <= i <= b < r has weakest wizard i, and its total is pre[b + 1] - pre[a].
        spread = (count_left * ends - count_right * starts) % MOD
        total = (total + x * spread) % MOD
    return total
