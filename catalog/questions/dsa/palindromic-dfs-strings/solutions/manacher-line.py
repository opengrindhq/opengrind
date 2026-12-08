def find_answer(parent: list[int], s: str) -> list[bool]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for node in range(1, n):
        children[parent[node]].append(node)

    # Visiting each node before its children, with the last child first, gives a pre-order that
    # reversed lists every node after its children, in increasing child order.
    preorder = []
    stack = [0]
    while stack:
        node = stack.pop()
        preorder.append(node)
        stack.extend(children[node])
    order = preorder[::-1]

    position = [0] * n
    for index, node in enumerate(order):
        position[node] = index
    # Every subtree is the block of `order` that ends at its root.
    size = [1] * n
    for node in order:
        if node:
            size[parent[node]] += size[node]

    # Letters with a separator between each, so odd and even palindromes both have a centre.
    text = ["#"]
    for node in order:
        text.append(s[node])
        text.append("#")
    m = len(text)
    radius = [0] * m
    center = right = 0
    for i in range(m):
        if i < right:
            radius[i] = min(right - i, radius[2 * center - i])
        while i - radius[i] - 1 >= 0 and i + radius[i] + 1 < m and text[i - radius[i] - 1] == text[i + radius[i] + 1]:
            radius[i] += 1
        if i + radius[i] > right:
            center, right = i, i + radius[i]

    answer = []
    for node in range(n):
        r = position[node]
        left = r - size[node] + 1
        # The block from `left` to `r` is a palindrome when the radius at its centre covers half of it.
        answer.append(radius[left + r + 1] >= r - left)
    return answer
