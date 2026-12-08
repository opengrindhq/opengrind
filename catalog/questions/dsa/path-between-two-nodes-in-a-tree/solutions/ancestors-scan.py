def path_between(parent: list[int], n1: int, n2: int) -> list[int]:
    ancestors = []
    x = n1
    while x != -1:
        ancestors.append(x)
        x = parent[x]
    below = []
    y = n2
    while y not in ancestors:
        below.append(y)
        y = parent[y]
    up = ancestors[:ancestors.index(y) + 1]
    return up + below[::-1]
