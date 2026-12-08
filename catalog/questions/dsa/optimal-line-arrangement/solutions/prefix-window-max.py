from collections import deque


def max_score(lengths: list[int], k: int, m: int) -> int:
    n = len(lengths)
    # q[i] is the total length of the first i words plus i, so words i..j-1 have width q[j] - q[i] - 1.
    q = [0] * (n + 1)
    for i, w in enumerate(lengths):
        q[i + 1] = q[i] + w + 1
    dp = [0] * (n + 1)
    starts = deque()  # starts in [s, j-1], best score first
    fits = deque()    # starts in [lo, t], best score first
    lo, t, pushed = 0, -1, 0
    for j in range(1, n + 1):
        # starts before lo are too wide for a line ending at word j-1
        while q[lo] < q[j] - 1 - k:
            lo += 1
        # starts up to t leave at most m spaces, so those lines are correct
        thr = q[j] - 1 - k + m
        while t + 1 <= j - 1 and q[t + 1] <= thr:
            t += 1
        while starts and dp[starts[-1]] <= dp[j - 1]:
            starts.pop()
        starts.append(j - 1)
        s = max(lo, t + 1)
        while starts and starts[0] < s:
            starts.popleft()
        best = None
        if starts:
            best = dp[starts[0]] - 1
        while pushed <= t:
            while fits and dp[fits[-1]] <= dp[pushed]:
                fits.pop()
            fits.append(pushed)
            pushed += 1
        while fits and fits[0] < lo:
            fits.popleft()
        if fits:
            cand = dp[fits[0]] + 1
            best = cand if best is None else max(best, cand)
        dp[j] = best
    return dp[n]
