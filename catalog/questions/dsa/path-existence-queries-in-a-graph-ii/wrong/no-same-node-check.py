def path_lengths(nums: list[int], max_diff: int, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: no special case for u equal to v, so a node to itself counts as one edge.
    n = len(nums)
    levels = 1
    while (1 << levels) <= n:
        levels += 1
    far = [0] * n
    j = 0
    for i in range(n):
        j = max(j, i)
        while j + 1 < n and nums[j + 1] - nums[i] <= max_diff:
            j += 1
        far[i] = j
    up = [far]
    for _ in range(1, levels):
        prev = up[-1]
        up.append([prev[prev[i]] for i in range(n)])
    group = [0] * n
    for i in range(1, n):
        group[i] = group[i - 1] if far[i - 1] >= i else group[i - 1] + 1
    answers = []
    for u, v in queries:
        if u > v:
            u, v = v, u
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
