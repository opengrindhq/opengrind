def distinct_in_subtrees(parent: list[int], labels: list[int], queries: list[int]) -> list[int]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)
    answers = []
    for u in queries:
        subtree = [u]  # the nodes found so far; it grows as we walk it
        seen = set()
        i = 0
        while i < len(subtree):
            v = subtree[i]
            seen.add(labels[v])
            subtree.extend(children[v])
            i += 1
        answers.append(len(seen))
    return answers
