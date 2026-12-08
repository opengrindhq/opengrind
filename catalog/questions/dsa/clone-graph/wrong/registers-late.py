def clone_graph(node):
    if node is None:
        return None
    copies = {}

    def copy_from(current):
        clone = Node(current.val)
        clone.neighbors = [copy_from(x) for x in current.neighbors]
        copies[current] = clone
        return clone

    return copy_from(node)
