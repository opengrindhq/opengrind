def max_tasks(tasks: list[list[int]], total_time: int) -> int:
    n = len(tasks)
    by_time = sorted(range(n), key=lambda i: tasks[i][1])
    rank = [0] * n
    for r, i in enumerate(by_time):
        rank[i] = r + 1
    count_tree = [0] * (n + 1)
    time_tree = [0] * (n + 1)
    top = 1
    while top * 2 <= n:
        top *= 2
    best = 0
    for i in sorted(range(n), key=lambda i: tasks[i][0]):
        position, duration = tasks[i]
        j = rank[i]
        while j <= n:
            count_tree[j] += 1
            time_tree[j] += duration
            j += j & -j
        budget = total_time - 2 * position
        idx, used, got = 0, 0, 0
        step = top
        while step:
            nxt = idx + step
            if nxt <= n and used + time_tree[nxt] <= budget:
                idx = nxt
                used += time_tree[nxt]
                got += count_tree[nxt]
            step //= 2
        best = max(best, got)
    return best
