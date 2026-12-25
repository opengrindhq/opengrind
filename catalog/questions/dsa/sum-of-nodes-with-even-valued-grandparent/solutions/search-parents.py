def sum_even_grandparent(root):
    looks = 0  # how many nodes all the searches looked at

    def parent_of(child):
        nonlocal looks
        stack = [root]
        while stack:
            node = stack.pop()
            looks += 1
            if node.left is child or node.right is child:
                return node
            stack += [below for below in (node.left, node.right) if below is not None]
        return None

    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        parent = parent_of(node)
        grand = parent_of(parent) if parent is not None else None
        if grand is not None and grand.val % 2 == 0:
            total += node.val
        stack += [child for child in (node.left, node.right) if child is not None]
    return total
