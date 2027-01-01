def build_tree(s: str) -> 'Node':
    starts = [i for i, ch in enumerate(s) if ch == '(']
    node_at: dict[int, Node] = {}  # Each node, by the position of its opening bracket.
    root = None
    for i in starts:
        node = Node(len(node_at) + 1, [])
        node_at[i] = node
        # Look back, past every pair that has closed, for the nearest bracket still open.
        closed = 0
        j = i - 1
        while j >= 0:
            if s[j] == ')':
                closed += 1
            elif closed > 0:
                closed -= 1
            else:
                break
            j -= 1
        if j < 0:
            root = node
        else:
            parent = node_at[j]
            parent.children.append(node)
    return root
