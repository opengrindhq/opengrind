def max_genetic_difference(parents, queries):
    n = len(parents)
    bits = 18
    children = [[] for _ in range(n)]
    root = 0
    for node, parent in enumerate(parents):
        if parent == -1:
            root = node
        else:
            children[parent].append(node)
    asks = [[] for _ in range(n)]
    for qi, (node, val) in enumerate(queries):
        asks[node].append((val, qi))

    # A binary trie over the values on the current root path. Each trie node counts the path values below it,
    # so a value can be taken out again when the walk leaves its node.
    size = n * bits + 2
    left = [0] * size
    right = [0] * size
    count = [0] * size
    free = 1
    answers = [0] * len(queries)
    stack = [root]
    while stack:
        node = stack.pop()
        if node >= 0:
            cur = 0
            for b in range(bits - 1, -1, -1):
                if (node >> b) & 1:
                    nxt = right[cur]
                    if nxt == 0:
                        nxt = free
                        free += 1
                        right[cur] = nxt
                else:
                    nxt = left[cur]
                    if nxt == 0:
                        nxt = free
                        free += 1
                        left[cur] = nxt
                count[nxt] += 1
                cur = nxt
            for val, qi in asks[node]:
                cur = 0
                res = 0
                for b in range(bits - 1, -1, -1):
                    want_one = 1 - ((val >> b) & 1)
                    child = right[cur] if want_one else left[cur]
                    if child and count[child] > 0:
                        res |= 1 << b
                        cur = child
                    else:
                        cur = left[cur] if want_one else right[cur]
                answers[qi] = res
            stack.append(~node)
            stack.extend(children[node])
        else:
            node = ~node
            cur = 0
            for b in range(bits - 1, -1, -1):
                cur = right[cur] if (node >> b) & 1 else left[cur]
                count[cur] -= 1
    return answers
