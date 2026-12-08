from collections import deque


def tree_queries(root, queries):
    # Wrong on purpose: the height only ever drops by one.
    depth = {root: 0}
    order = []
    queue = deque([root])
    while queue:
        node = queue.popleft()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                depth[child] = depth[node] + 1
                queue.append(child)
    tallest = max(depth.values())
    deepest = {node for node in order if depth[node] == tallest}
    by_value = {node.val: node for node in order}

    def holds_deepest(start):
        stack = [start]
        while stack:
            node = stack.pop()
            if node in deepest:
                return True
            for child in (node.left, node.right):
                if child is not None:
                    stack.append(child)
        return False

    return [tallest - 1 if holds_deepest(by_value[q]) else tallest for q in queries]
