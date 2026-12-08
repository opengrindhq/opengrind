def find_answer(parent: list[int], s: str) -> list[bool]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for node in range(1, n):
        children[parent[node]].append(node)

    answer = []
    for start in range(n):
        letters = []
        stack = [start]
        # Wrong on purpose: a node's letter is written before its children's letters.
        while stack:
            node = stack.pop()
            letters.append(s[node])
            for child in reversed(children[node]):
                stack.append(child)
        text = "".join(letters)
        answer.append(text == text[::-1])
    return answer
