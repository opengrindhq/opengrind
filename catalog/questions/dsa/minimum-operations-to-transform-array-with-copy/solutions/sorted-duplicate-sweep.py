def min_operations(a, b):
    a = sorted(a)
    b = sorted(b)
    n = len(a)
    # before[k]: gaps of the entries before a[k]. after[k]: gaps of those after it.
    before, after = [0] * (n + 1), [0] * (n + 1)
    for i in range(n):
        gap = abs(a[i] - b[i])
        before[i + 1] = before[i] + gap
    for j in range(n - 2, -1, -1):
        right = j + 1
        gap = abs(a[right] - b[right + 1])
        after[j] = after[right] + gap
    best = float("inf")
    for k in range(n):
        source, small, large = a[k], b[k], b[k + 1]
        spread = max(source, large) - min(source, small)
        total = before[k] + spread + after[k]
        best = min(best, total)
    return best + 1
