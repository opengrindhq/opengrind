def clone_graph(node):
    if node is None:
        return None
    copies = {}
    def copy(n):
        if n in copies:
            return copies[n]
        c = copies[n] = Node(n.val)
        c.neighbors = [copy(x) for x in n.neighbors]
        return c
    return copy(node)
