def diameter_of_binary_tree(root):
    def height(node):
        if node is None:
            return 0
        return 1 + max(height(node.left), height(node.right))

    def best(node):
        if node is None:
            return 0
        through_here = height(node.left) + height(node.right)
        return max(through_here, best(node.left), best(node.right))

    return best(root)
