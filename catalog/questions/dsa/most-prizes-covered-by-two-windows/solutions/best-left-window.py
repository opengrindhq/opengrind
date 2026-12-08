from bisect import bisect_left


def maximize_win(prize_positions, k):
    xs = prize_positions
    n = len(xs)
    # cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
    cnt = [0] * n
    r = 0
    for i in range(n):
        r = max(r, i)
        while r < n and xs[r] <= xs[i] + k:
            r += 1
        cnt[i] = r - i
    # best[t]: the most prizes one window covers when it starts at index 0 through t.
    best = []
    run = 0
    for c in cnt:
        run = max(run, c)
        best.append(run)
    ans = 0
    for i in range(n):
        # A window starting at xs[j] ends before xs[i] when xs[j] < xs[i] - k.
        t = bisect_left(xs, xs[i] - k) - 1
        before = best[t] if t >= 0 else 0
        ans = max(ans, cnt[i] + before)
    return ans
