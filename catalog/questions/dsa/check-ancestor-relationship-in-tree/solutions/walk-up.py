def is_ancestor(parent: list[int], xs: list[int], ys: list[int]) -> list[bool]:
    result = []
    for x, y in zip(xs, ys):
        v = y
        found = False
        while v != -1:
            if v == x:
                found = True
                break
            v = parent[v]
        result.append(found)
    return result
