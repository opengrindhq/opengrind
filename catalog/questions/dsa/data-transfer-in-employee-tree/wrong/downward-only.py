def data_transfer_order(values: list[int], parents: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: walks only into children, as if the start were always the root.
    n = len(values)
    children = [[] for _ in range(n)]
    for child, parent in enumerate(parents):
        if parent >= 0:
            children[parent].append(child)
    for kids in children:
        kids.sort(key=lambda v: values[v])
    answers = []
    for start, k in queries:
        order = []
        stack = [start]
        while stack:
            node = stack.pop()
            order.append(values[node])
            for kid in reversed(children[node]):
                stack.append(kid)
        answers.append(order[k - 1])
    return answers
