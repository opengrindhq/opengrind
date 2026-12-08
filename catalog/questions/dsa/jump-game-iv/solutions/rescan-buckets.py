from collections import deque


def min_jumps(arr: list[int]) -> int:
    # Each expanded index scans its whole value group again, even the members already seen.
    n = len(arr)
    by_value = {}
    for i, v in enumerate(arr):
        by_value.setdefault(v, []).append(i)
    dist = [-1] * n
    dist[0] = 0
    queue = deque([0])
    while queue:
        i = queue.popleft()
        if i == n - 1:
            return dist[i]
        for j in [i - 1, i + 1] + by_value[arr[i]]:
            if 0 <= j < n and dist[j] < 0:
                dist[j] = dist[i] + 1
                queue.append(j)
    return -1
