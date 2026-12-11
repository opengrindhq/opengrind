def sequence_reconstruction(nums: list[int], sequences: list[list[int]]) -> bool:
    # Wrong on purpose: learns the values only from pairs, so a value named alone is never counted.
    after = {}
    indegree = {}
    for seq in sequences:
        for i in range(1, len(seq)):
            a, b = seq[i - 1], seq[i]
            after.setdefault(a, []).append(b)
            after.setdefault(b, [])
            indegree[a] = indegree.get(a, 0)
            indegree[b] = indegree.get(b, 0) + 1
    if len(after) != len(nums):
        return False
    queue = [v for v in after if indegree[v] == 0]
    head = 0
    while head < len(queue):
        if len(queue) - head > 1:
            return False
        v = queue[head]
        head += 1
        for w in after[v]:
            indegree[w] -= 1
            if indegree[w] == 0:
                queue.append(w)
    return head == len(nums)
