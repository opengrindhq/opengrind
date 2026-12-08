from collections import deque


def door_crossing_times(arrival: list[int], state: list[int]) -> list[int]:
    n = len(arrival)
    queues = [deque(), deque()]  # index 0 enters, 1 exits
    ans = [0] * n
    t = 0
    i = 0
    served = 0
    last_dir = 1
    last_time = -2
    while served < n:
        if not queues[0] and not queues[1] and arrival[i] > t:
            t = arrival[i]
        while i < n and arrival[i] <= t:
            queues[state[i]].append(i)
            i += 1
        first = last_dir if last_time == t - 1 else 1
        d = first if queues[first] else 1 - first
        ans[queues[d].popleft()] = t
        served += 1
        last_dir, last_time = d, t
        t += 1
    return ans
