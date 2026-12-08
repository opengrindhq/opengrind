def build_tree(s: str) -> 'Node':
    stack: list[Node] = []
    root = None
    count = 0
    for ch in s:
        if ch == '(':
            count += 1
            node = Node(count, [])
            if stack:
                stack[-1].children.append(node)
            else:
                root = node
            stack.append(node)
        else:
            stack.pop()
    return root
