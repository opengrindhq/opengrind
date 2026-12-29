def find_answer(parent: list[int], s: str) -> list[bool]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for child in range(1, n):
        children[parent[child]].append(child)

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
                for kid in reversed(children[node]):
                    stack.append((kid, False))
        text = "".join(letters)
        backwards = text[::-1]
        answer.append(text == backwards)
    return answer
