from collections import deque


def min_pieces(s: str, frame: int) -> int:
    n = len(s)
    INF = float('inf')
    dp = [INF] * (n + 1)
    dp[0] = 0
    window = deque()
    pushed = -1
    last_pair = -1
    for i in range(1, n + 1):
        if i >= 2 and s[i - 2] == s[i - 1]:
            last_pair = i - 2
        while pushed < last_pair:
            pushed += 1
            while window and dp[window[-1]] >= dp[pushed]:
                window.pop()
            window.append(pushed)
        low = max(0, i - frame)
        while window and window[0] < low:
            window.popleft()
        if window:
            dp[i] = dp[window[0]] + 1
    return -1 if dp[n] == INF else dp[n]
