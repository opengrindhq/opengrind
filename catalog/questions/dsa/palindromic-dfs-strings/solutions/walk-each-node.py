def find_answer(parent: list[int], s: str) -> list[bool]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for node in range(1, n):
        children[parent[node]].append(node)

    answer = []
    for start in range(n):
        letters = []
        # A stack of (node, finished): a node's letter is added after its children, the children in increasing order.
        stack = [(start, False)]
        while stack:
            node, finished = stack.pop()
            if finished:
                letters.append(s[node])
            else:
                stack.append((node, True))
                for child in reversed(children[node]):
                    stack.append((child, False))
        text = "".join(letters)
        answer.append(text == text[::-1])
    return answer
