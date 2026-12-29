from bisect import bisect_left


def maximize_win(prize_positions, k):
    xs = prize_positions  # sorted
    n = len(xs)
    # cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
    cnt = [0] * n
    r = 0  # the first prize past the window
    for i in range(n):
        start = xs[i]
        end = start + k
        r = max(r, i)
        while r < n and xs[r] <= end:
            r += 1
        cnt[i] = r - i
    # best[j]: the most prizes one window covers when it starts at index 0 through j.
    best = [0] * n
    top = 0
    for j in range(n):
        top = max(top, cnt[j])
        best[j] = top
    ans = 0
    for later in range(n):
        # The earlier window ends before xs[later] only if it starts before this limit.
        limit = xs[later] - k
        t = bisect_left(xs, limit) - 1  # the last prize it may start at
        before = best[t] if t >= 0 else 0
        total = cnt[later] + before
        ans = max(ans, total)
    return ans
