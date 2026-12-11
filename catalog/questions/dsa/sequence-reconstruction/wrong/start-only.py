def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    # Wrong on purpose: demands one starting value, then never checks for a choice again.
    n = len(nums)
    indegree = [0] * (n + 1)
    seen = [False] * (n + 1)
    for seq in sequences:
        for i, v in enumerate(seq):
            seen[v] = True
            if i > 0:
                indegree[v] += 1
    if not all(seen[1:]):
        return False
    starts = [v for v in range(1, n + 1) if indegree[v] == 0]
    return len(starts) == 1
