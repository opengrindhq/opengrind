def path_between(parent: list[int], n1: int, n2: int) -> list[int]:
    # Wrong on purpose: climb both nodes to the root, then join the two walks through the root.
    up1 = [n1]
    while parent[up1[-1]] != -1:
        up1.append(parent[up1[-1]])
    up2 = [n2]
    while parent[up2[-1]] != -1:
        up2.append(parent[up2[-1]])
    return up1 + up2[-2::-1]
