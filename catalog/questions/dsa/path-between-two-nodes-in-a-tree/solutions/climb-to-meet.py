def path_between(parent: list[int], n1: int, n2: int) -> list[int]:
    depth1 = 0
    x = n1
    while parent[x] != -1:
        x = parent[x]
        depth1 += 1
    depth2 = 0
    y = n2
    while parent[y] != -1:
        y = parent[y]
        depth2 += 1
    a, b = n1, n2
    left, right = [], []
    while depth1 > depth2:
        left.append(a)
        a = parent[a]
        depth1 -= 1
    while depth2 > depth1:
        right.append(b)
        b = parent[b]
        depth2 -= 1
    while a != b:
        left.append(a)
        right.append(b)
        a = parent[a]
        b = parent[b]
    left.append(a)
    return left + right[::-1]
