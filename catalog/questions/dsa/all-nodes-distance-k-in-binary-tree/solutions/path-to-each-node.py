def distance_k(root, target, k):
    def root_path(goal):
        path = []

        def walk(node):
            if node is None:
                return False
            path.append(node)
            if node is goal or walk(node.left) or walk(node.right):
                return True
            path.pop()
            return False

        walk(root)
        return path

    target_path = root_path(target)
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        stack.extend(c for c in (node.left, node.right) if c is not None)

    answer = []
    for node in nodes:
        other = root_path(node)
        shared = 0
        while (shared < len(other) and shared < len(target_path)
               and other[shared] is target_path[shared]):
            shared += 1
        if len(other) + len(target_path) - 2 * shared == k:
            answer.append(node.val)
    return answer
