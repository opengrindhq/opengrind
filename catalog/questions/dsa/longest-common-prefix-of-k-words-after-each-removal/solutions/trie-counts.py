def longest_common_prefix(words: list[str], k: int) -> list[int]:
    # Node 0 is the root. A child always has a larger index than its parent.
    children = [{}]
    depth = [0]
    count = [0]
    paths = []
    for word in words:
        node = 0
        count[0] += 1
        path = [0]
        for ch in word:
            nxt = children[node].get(ch)
            if nxt is None:
                nxt = len(children)
                children[node][ch] = nxt
                children.append({})
                depth.append(depth[node] + 1)
                count.append(0)
            node = nxt
            count[node] += 1
            path.append(node)
        paths.append(path)

    # best[v]: the deepest node in v's subtree with at least k words, or -1.
    best = [-1] * len(children)
    for node in range(len(children) - 1, -1, -1):
        if count[node] >= k:
            best[node] = depth[node]
        for child in children[node].values():
            best[node] = max(best[node], best[child])

    answer = []
    for path in paths:
        result = 0
        for t, node in enumerate(path):
            # Removing the word lowers this node's count by one, so it needs k + 1 words to stay shared.
            if count[node] >= k + 1:
                result = max(result, depth[node])
            following = path[t + 1] if t + 1 < len(path) else -1
            for child in children[node].values():
                if child != following:
                    result = max(result, best[child])
        answer.append(result)
    return answer
