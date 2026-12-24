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
    queue = [value for value in range(1, n + 1) if indegree[value] == 0]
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
