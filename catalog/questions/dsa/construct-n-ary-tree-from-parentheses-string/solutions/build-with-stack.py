def build_tree(s: str) -> 'Node':
    stack: list[Node] = []
    root = None
    count = 0
    for ch in s:
        if ch == '(':
            count += 1
            node = Node(count, [])
            if stack:
                parent = stack[-1]
                parent.children.append(node)
            else:
                root = node
            stack.append(node)
        else:
            node = stack.pop()  # The pair that just closed: its node gets no more children.
    return root
