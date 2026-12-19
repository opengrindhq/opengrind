def clone_graph(node):
    if node is None:
        return None
    copies = {}

    def clone_from(current):
        if current in copies:
            return copies[current]
        clone = copies[current] = Node(current.val)
        for x in current.neighbors:
            clone.neighbors.append(clone_from(x))
        return clone

    return clone_from(node)
