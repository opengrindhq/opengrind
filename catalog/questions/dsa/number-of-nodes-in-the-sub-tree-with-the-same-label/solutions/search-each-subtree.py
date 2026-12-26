def count_sub_trees(n: int, edges: list[list[int]], labels: str) -> list[int]:
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)

    # Parent of each node when the tree is rooted at node 0.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    stack = [0]
    while stack:
        node = stack.pop()
        for nxt in neighbours[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                stack.append(nxt)

    answer = []
    for root in range(n):
        # List the subtree by walking down from its root, never back up through a parent.
        subtree = [root]
        count = 0
        for node in subtree:
            if labels[node] == labels[root]:
                count += 1
            for nxt in neighbours[node]:
                if nxt != parent[node]:
                    subtree.append(nxt)
        answer.append(count)
    return answer
