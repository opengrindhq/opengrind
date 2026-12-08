def subtree_with_all_deepest(root):
    # Wrong on purpose: follows the side with more nodes, not the side that reaches deeper.
    def size(node):
        return 0 if node is None else 1 + size(node.left) + size(node.right)

    node = root
    while True:
        ls, rs = size(node.left), size(node.right)
        if ls > rs:
            node = node.left
        elif rs > ls:
            node = node.right
        else:
            return node
