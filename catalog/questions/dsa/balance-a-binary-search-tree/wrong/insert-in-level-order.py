from collections import deque


def balance_bst(root):
    # Wrong on purpose: rebuilds by inserting the values in level order, so a chain stays a chain.
    new_root = None
    queue = deque([root])
    while queue:
        node = queue.popleft()
        if node is None:
            continue
        new_root = _insert(new_root, node.val)
        queue.append(node.left)
        queue.append(node.right)
    return new_root


def _insert(root, val):
    if root is None:
        return TreeNode(val)
    node = root
    while True:
        if val < node.val:
            if node.left is None:
                node.left = TreeNode(val)
                return root
            node = node.left
        else:
            if node.right is None:
                node.right = TreeNode(val)
                return root
            node = node.right
