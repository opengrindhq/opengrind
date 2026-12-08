def beautiful_indices(s, a, b, k):
    n = len(s)
    far = 10 ** 9
    gap = [far] * n
    last = -far
    for j in range(n):
        if s.startswith(b, j):
            last = j
        gap[j] = j - last
    nxt = far
    for j in range(n - 1, -1, -1):
        if s.startswith(b, j):
            nxt = j
        gap[j] = min(gap[j], nxt - j)
    return [i for i in range(n - len(a) + 1) if gap[i] <= k and s.startswith(a, i)]
