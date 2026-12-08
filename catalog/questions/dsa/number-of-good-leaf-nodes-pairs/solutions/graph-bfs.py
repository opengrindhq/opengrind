from collections import deque


def count_pairs(root, distance: int) -> int:
    if not root:
        return 0

    adj = {}
    leaves = []

    def build(node, parent):
        if not node:
            return
        adj[node] = []
        if parent:
            adj[node].append(parent)
            adj[parent].append(node)
        if not node.left and not node.right:
            leaves.append(node)
        build(node.left, node)
        build(node.right, node)

    build(root, None)

    leaf_set = set(leaves)
    total_pairs = 0

    for leaf in leaves:
        queue = deque([(leaf, 0)])
        visited = {leaf}
        while queue:
            curr, dist = queue.popleft()
            if dist > 0 and curr in leaf_set:
                total_pairs += 1
            if dist < distance:
                for neighbor in adj[curr]:
                    if neighbor not in visited:
                        visited.add(neighbor)
                        queue.append((neighbor, dist + 1))

    return total_pairs // 2
