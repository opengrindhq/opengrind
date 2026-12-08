def tree_from_string(s: str):
    # Wrong on purpose: reads the minus sign as nothing, so negative values come out positive.
    root = None
    stack = []
    i, n = 0, len(s)
    while i < n:
        c = s[i]
        if c == "(":
            if i + 1 < n and s[i + 1] == ")":
                stack[-1][1] += 1
                i += 2
            else:
                i += 1
        elif c == ")":
            stack.pop()
            i += 1
        elif c == "-":
            i += 1
        else:
            j = i
            while j < n and s[j].isdigit():
                j += 1
            node = TreeNode(int(s[i:j]), None, None)
            if stack:
                parent = stack[-1]
                if parent[1] == 0:
                    parent[0].left = node
                else:
                    parent[0].right = node
                parent[1] += 1
            else:
                root = node
            stack.append([node, 0])
            i = j
    return root
