def min_operations(a, b):
    a = sorted(a)
    b = sorted(b)
    n = len(a)
    pre = [0] * (n + 1)
    for t in range(n):
        pre[t + 1] = pre[t] + abs(a[t] - b[t])
    suf = [0] * (n + 1)
    for t in range(n - 2, -1, -1):
        suf[t] = suf[t + 1] + abs(a[t + 1] - b[t + 2])
    best = min(pre[k] + suf[k] + max(a[k], b[k + 1]) - min(a[k], b[k]) for k in range(n))
    return best + 1
