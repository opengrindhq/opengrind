def count_special_nodes(encoding: list[int]) -> int:
    n = len(encoding) // 2
    values = [encoding[0]]
    parent = [-1]
    pos = 1
    for node in range(n):
        k = encoding[pos]
        pos += 1
        for _ in range(k):
            values.append(encoding[pos])
            parent.append(node)
            pos += 1
    count = 0
    for i in range(n):
        path = []
        up = i
        while up != -1:
            path.append(up)
            up = parent[up]
        different = {values[p] for p in path}
        if len(different) == len(path):
            count += 1
    return count
