from collections import deque


def door_crossing_times(arrival: list[int], state: list[int]) -> list[int]:
    # Wrong on purpose: the door keeps its last direction even after sitting idle.
    n = len(arrival)
    queues = [deque(), deque()]
    ans = [0] * n
    t = 0
    i = 0
    served = 0
    last_dir = 1
    while served < n:
        if not queues[0] and not queues[1] and arrival[i] > t:
            t = arrival[i]
        while i < n and arrival[i] <= t:
            queues[state[i]].append(i)
            i += 1
        d = last_dir if queues[last_dir] else 1 - last_dir
        person = queues[d][0]
        ans[person] = t
        queues[d].popleft()
        served += 1
        last_dir = d
        t += 1
    return ans
