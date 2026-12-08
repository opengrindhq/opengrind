def sum_even_grandparent(root):
    def parent_of(child):
        stack = [root]
        while stack:
            node = stack.pop()
            if node is None:
                continue
            if node.left is child or node.right is child:
                return node
            stack.append(node.left)
            stack.append(node.right)
        return None

    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        parent = parent_of(node)
        grand = parent_of(parent) if parent is not None else None
        if grand is not None and grand.val % 2 == 0:
            total += node.val
        stack.append(node.left)
        stack.append(node.right)
    return total
