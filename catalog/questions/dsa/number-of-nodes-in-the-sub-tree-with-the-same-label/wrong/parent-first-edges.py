def count_sub_trees(n: int, edges: list[list[int]], labels: str) -> list[int]:
    # Wrong on purpose: the first number of each edge is taken to be the parent.
    children = [[] for _ in range(n)]
    for a, b in edges:
        children[a].append(b)
    order = []
    stack = [0]
    while stack:
        node = stack.pop()
        order.append(node)
        stack.extend(children[node])
    counts: list[list[int]] = [[] for _ in range(n)]
    answer = [0] * n
    for node in reversed(order):
        total = [0] * 26
        total[ord(labels[node]) - ord("a")] += 1
        for child in children[node]:
            for letter in range(26):
                total[letter] += counts[child][letter]
        counts[node] = total
        answer[node] = total[ord(labels[node]) - ord("a")]
    return answer
