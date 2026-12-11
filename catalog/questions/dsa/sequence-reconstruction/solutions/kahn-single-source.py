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
    # A value no list mentions is not needed, so a shorter sequence than nums exists.
    if not all(seen[1:]):
        return False
    queue = [v for v in range(1, n + 1) if indegree[v] == 0]
    head = 0
    while head < len(queue):
        # Two values free at once could go in either order: two shortest sequences.
        if len(queue) - head > 1:
            return False
        v = queue[head]
        head += 1
        for w in after[v]:
            indegree[w] -= 1
            if indegree[w] == 0:
                queue.append(w)
    return head == n
