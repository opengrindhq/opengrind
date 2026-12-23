def distance_k(root, target, k):
    def root_path(goal):
        path = []

        def walk(node):
            path.append(node)
            if node is goal or (node.left and walk(node.left)) or (node.right and walk(node.right)):
                return True
            path.pop()
            return False

        walk(root)
        return path

    target_path = root_path(target)
    answer = []
    stack = [root]
    while stack:
        node = stack.pop()
        path = root_path(node)
        shared = 0
        while shared < min(len(path), len(target_path)) and path[shared] is target_path[shared]:
            shared += 1
        meet = path[shared - 1]  # the last node on both paths
        up = len(target_path) - shared  # edges from target up to meet
        down = len(path) - shared  # edges from meet down to node
        distance = up + down
        if distance == k:
            answer.append(node.val)
        stack.extend(child for child in (node.left, node.right) if child is not None)
    return answer
