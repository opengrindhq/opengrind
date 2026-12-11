def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    n = len(nums)
    after = [[] for _ in range(n + 1)]
    indegree = [0] * (n + 1)
    seen = [False] * (n + 1)
    for seq in sequences:
        for i, v in enumerate(seq):
            seen[v] = True
            if i > 0:
                after[seq[i - 1]].append(v)
                indegree[v] += 1
    if not all(seen[1:]):
        return False
    placed = [False] * (n + 1)
    for _ in range(n):
        # Look through every value still waiting for the ones with nothing left before them.
        free = [v for v in range(1, n + 1) if not placed[v] and indegree[v] == 0]
        if len(free) != 1:
            return False
        v = free[0]
        placed[v] = True
        for w in after[v]:
            indegree[w] -= 1
    return True
