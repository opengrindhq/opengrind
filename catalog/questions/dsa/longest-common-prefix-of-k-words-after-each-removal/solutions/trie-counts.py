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
            if ch not in children[node]:
                children[node][ch] = len(children)
                children.append({})
                depth.append(depth[node] + 1)
                count.append(0)
            node = children[node][ch]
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
    for w, path in enumerate(paths):
        on_path = 0  # the longest prefix still shared by k words on the removed word's path
        off_path = 0  # the longest one in the branches that leave the path
        for t, node in enumerate(path):
            left = count[node] - 1  # the removed word no longer passes through this node
            if left >= k:
                on_path = max(on_path, depth[node])
            following = path[t + 1] if t + 1 < len(path) else -1
            for child in children[node].values():
                if child != following:
                    off_path = max(off_path, best[child])
        answer.append(max(on_path, off_path))
    return answer
