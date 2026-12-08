def clone_graph(node):
    if node is None:
        return None
    clone = Node(node.val)
    clone.neighbors = [Node(x.val) for x in node.neighbors]
    return clone
