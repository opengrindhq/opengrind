def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    n = len(nums)
    seen = [False] * (n + 1)
    arrows = []  # one for each two neighbours inside a list: the first comes before the second
    for seq in sequences:
        for j, value in enumerate(seq):
            seen[value] = True
            if j > 0:
                arrows.append((seq[j - 1], value))
    # A value no list mentions is not needed, so a shorter sequence than nums exists.
    if not all(seen[1:]):
        return False
    after = [[] for _ in range(n + 1)]
    indegree = [0] * (n + 1)
    for a, b in arrows:
        after[a].append(b)
        indegree[b] += 1
    placed = [False] * (n + 1)
    order = []
    for _ in range(n):
        # Look through every value still waiting for the ones with no arrow left into them.
        waiting = [value for value in range(1, n + 1) if not placed[value]]
        free = [value for value in waiting if indegree[value] == 0]
        if len(free) != 1:
            return False
        v = free[0]
        placed[v] = True
        order.append(v)
        for w in after[v]:
            indegree[w] -= 1
    return True
