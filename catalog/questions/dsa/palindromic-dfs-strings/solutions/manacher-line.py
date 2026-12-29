def find_answer(parent: list[int], s: str) -> list[bool]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for child in range(1, n):
        children[parent[child]].append(child)

    # Each node before its children, the last child first. Read backwards, that is every node after
    # its children, in increasing child order.
    preorder = []
    stack = [0]
    while stack:
        top = stack.pop()
        preorder.append(top)
        stack.extend(children[top])
    order = preorder[::-1]
    line = [s[v] for v in order]

    # Every node's string is the block of `line` that ends at the node.
    size = [1] * n
    first = [0] * n
    last = [0] * n
    for end, node in enumerate(order):
        start = end - size[node] + 1
        first[node], last[node] = start, end
        if node:
            size[parent[node]] += size[node]

    # A separator on each side of every letter, so odd and even blocks both have a middle.
    text = ["#"]
    for letter in line:
        text.append(letter)
        text.append("#")
    m = len(text)

    # radius[i]: how many steps out from i the two sides still match.
    radius = [0] * m
    # The palindrome found so far that ends furthest right.
    left = right = 0
    for i in range(m):
        known = 0
        if i < right:
            mirror = left + right - i
            known = min(right - i, radius[mirror])
        low, high = i - known - 1, i + known + 1
        while low >= 0 and high < m and text[low] == text[high]:
            low -= 1
            high += 1
        radius[i] = high - i - 1
        if high - 1 > right:
            left, right = low + 1, high - 1

    answer = []
    for x in range(n):
        middle = first[x] + last[x] + 1
        # Steps from the middle of the block to its last letter.
        need = last[x] - first[x]
        answer.append(radius[middle] >= need)
    return answer
