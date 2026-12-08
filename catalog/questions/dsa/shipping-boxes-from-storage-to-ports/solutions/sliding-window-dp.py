from collections import deque


def min_trips(boxes, ports_count, max_boxes, max_weight):
    n = len(boxes)
    ports = [port for port, _ in boxes]
    prefix = [0] * (n + 1)
    for i, (_, weight) in enumerate(boxes):
        prefix[i + 1] = prefix[i] + weight
    # switches[x]: how many times the port changes between neighbours among the first x boxes.
    switches = [0] * (n + 1)
    for x in range(2, n + 1):
        switches[x] = switches[x - 1] + (ports[x - 1] != ports[x - 2])
    dp = [0] * (n + 1)
    # A load that covers boxes j..i-1 costs 2 + switches[i] - switches[j + 1]. The best j is a
    # minimum of dp[j] - switches[j + 1] over the loads that fit, kept in a monotonic deque.
    window = deque()
    lo = 0
    for i in range(1, n + 1):
        j = i - 1
        key = dp[j] - switches[j + 1]
        while window and window[-1][1] >= key:
            window.pop()
        window.append((j, key))
        while prefix[i] - prefix[lo] > max_weight or i - lo > max_boxes:
            lo += 1
        while window[0][0] < lo:
            window.popleft()
        dp[i] = switches[i] + 2 + window[0][1]
    return dp[n]
