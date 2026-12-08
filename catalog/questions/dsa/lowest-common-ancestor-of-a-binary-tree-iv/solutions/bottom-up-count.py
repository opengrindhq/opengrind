def lowest_common_ancestor(root, nodes):
    targets = set(nodes)
    # Breadth-first order puts every node before its children; walking it backwards handles children first.
    order = [root]
    for node in order:
        if node.left:
            order.append(node.left)
        if node.right:
            order.append(node.right)
    count = {}
    answer = None
    for node in reversed(order):
        total = 1 if node.val in targets else 0
        if node.left:
            total += count[node.left.val]
        if node.right:
            total += count[node.right.val]
        count[node.val] = total
        # The first full count walking backwards is the deepest node that covers every listed node.
        if answer is None and total == len(targets):
            answer = node.val
    return answer
