def build_tree(s: str) -> 'Node':
    # Wrong on purpose: new nodes hang under the last node opened, even after its pair has closed.
    root = None
    last = None
    count = 0
    for ch in s:
        if ch == '(':
            count += 1
            node = Node(count, [])
            if last is None:
                root = node
            else:
                last.children.append(node)
            last = node
    return root
