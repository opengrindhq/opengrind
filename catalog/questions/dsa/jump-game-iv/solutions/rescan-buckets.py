from collections import deque


def min_jumps(arr: list[int]) -> int:
    n = len(arr)
    by_value = {}
    for at, v in enumerate(arr):
        by_value.setdefault(v, []).append(at)
    dist = [-1] * n  # fewest jumps to each index; -1 means not reached yet
    dist[0] = 0
    queue = deque([0])
    while queue:
        i = queue.popleft()
        group = by_value[arr[i]]
        if i == n - 1:
            return dist[i]
        # Every index reads its whole group again, even the members already reached.
        for j in [i - 1, i + 1] + group:
            if 0 <= j < n and dist[j] < 0:
                dist[j] = dist[i] + 1
                queue.append(j)
    return -1
