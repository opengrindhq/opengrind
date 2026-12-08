def clone_graph(node):
    if node is None:
        return None
    copies = {}

    def copy_from(current):
        if current in copies:
            return copies[current]
        clone = copies[current] = Node(current.val)
        clone.neighbors = [copy_from(x) for x in current.neighbors]
        return clone

    return copy_from(node)
