def component_value(nums: list[int], edges: list[list[int]]) -> int:
    n = len(nums)
    total = sum(nums)
    neighbors = [[] for _ in range(n)]
    for a, b in edges:
        neighbors[a].append(b)
        neighbors[b].append(a)

    # Root the tree at node 0. Every node comes before its children in `order`.
    parent = [-1] * n
    order = []
    seen = [False] * n
    seen[0] = True
    todo = [0]
    while todo:
        node = todo.pop()
        order.append(node)
        for nxt in neighbors[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                todo.append(nxt)

    def cut_groups(target: int) -> int:
        """How many pieces worth `target` the tree splits into, or 0 when it can't."""
        left = nums[:]  # left[v]: the worth of v and what is still joined below it
        cuts = 0
        for v in reversed(order):  # each node after all the nodes below it
            held = left[v]
            p = parent[v]
            if held > target:
                return 0
            if held == target:
                cuts += 1
                left[v] = 0
            if p != -1:
                left[p] += left[v]
        return cuts

    for pieces in range(n, 0, -1):
        rest = total % pieces
        if rest == 0:
            target = total // pieces
            cuts = cut_groups(target)
            if cuts == pieces:
                return pieces - 1
    return 0
