def clone_graph(node):
    if node is None:
        return None
    originals, copies = [], []
    stack = [node]
    while stack:
        current = stack.pop()
        if any(seen is current for seen in originals):
            continue
        originals.append(current)
        copies.append(Node(current.val))
        stack.extend(current.neighbors)

    def index_of(target):
        for i, original in enumerate(originals):
            if original is target:
                return i

    for i, original in enumerate(originals):
        copies[i].neighbors = [copies[index_of(x)] for x in original.neighbors]
    return copies[0]
