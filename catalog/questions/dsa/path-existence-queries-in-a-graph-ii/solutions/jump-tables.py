def path_lengths(nums: list[int], max_diff: int, queries: list[list[int]]) -> list[int]:
    n = len(nums)
    levels = 1
    while (1 << levels) <= n:
        levels += 1
    # far[i] is the last index one edge can reach from i. Values are sorted, so that is a run.
    far = [0] * n
    j = 0
    for i in range(n):
        j = max(j, i)
        while j + 1 < n and nums[j + 1] - nums[i] <= max_diff:
            j += 1
        far[i] = j
    # up[k][i] is where 2^k farthest jumps from i land.
    up = [far]
    for _ in range(1, levels):
        prev = up[-1]
        up.append([prev[prev[i]] for i in range(n)])
    # Neighbours share a group exactly when one edge joins them.
    group = [0] * n
    for i in range(1, n):
        group[i] = group[i - 1] if far[i - 1] >= i else group[i - 1] + 1
    answers = []
    for u, v in queries:
        if u > v:
            u, v = v, u
        if u == v:
            answers.append(0)
            continue
        if group[u] != group[v]:
            answers.append(-1)
            continue
        cur, steps = u, 0
        for k in reversed(range(levels)):
            if up[k][cur] < v:
                cur = up[k][cur]
                steps += 1 << k
        answers.append(steps + 1)
    return answers
