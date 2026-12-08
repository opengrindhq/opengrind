from collections import deque


def flips_for_limit(s: str, limit: int) -> int:
    # Fewest flips so that every run in the result is at most `limit` long.
    n = len(s)
    # mis[v][k]: how many of the first k characters differ from v.
    mis = [[0] * (n + 1), [0] * (n + 1)]
    for k, ch in enumerate(s):
        mis[0][k + 1] = mis[0][k] + (ch == "1")
        mis[1][k + 1] = mis[1][k] + (ch == "0")
    # dp[v][i]: fewest flips for the first i characters, when the last block has value v.
    dp = [[0] * (n + 1), [0] * (n + 1)]
    # key[v][a] = dp[1 - v][a] - mis[v][a], for a block that starts at a and has value v.
    key = [[0] * (n + 1), [0] * (n + 1)]
    window = [deque([0]), deque([0])]
    for i in range(1, n + 1):
        a = i - 1
        for v in (0, 1):
            if a > 0:
                key[v][a] = dp[1 - v][a] - mis[v][a]
                q = window[v]
                while q and key[v][q[-1]] >= key[v][a]:
                    q.pop()
                q.append(a)
            q = window[v]
            while q[0] < i - limit:
                q.popleft()
            dp[v][i] = mis[v][i] + key[v][q[0]]
    return min(dp[0][n], dp[1][n])


def min_length(s: str, num_ops: int) -> int:
    # Fewer flips are needed as the limit grows, so binary search the smallest affordable limit.
    lo, hi = 1, len(s)
    while lo < hi:
        mid = (lo + hi) // 2
        if flips_for_limit(s, mid) <= num_ops:
            hi = mid
        else:
            lo = mid + 1
    return lo
