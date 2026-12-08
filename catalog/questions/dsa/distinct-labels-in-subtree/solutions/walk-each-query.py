def distinct_in_subtrees(parent: list[int], labels: list[int], queries: list[int]) -> list[int]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)
    answers = []
    for u in queries:
        seen = set()
        stack = [u]
        while stack:
            v = stack.pop()
            seen.add(labels[v])
            stack.extend(children[v])
        answers.append(len(seen))
    return answers
