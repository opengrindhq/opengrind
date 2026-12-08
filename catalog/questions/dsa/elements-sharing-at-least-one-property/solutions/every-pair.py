def shared_property_ids(elements: list[list[int]]) -> list[int]:
    n = len(elements)
    found = [False] * n
    for i in range(n):
        for j in range(i + 1, n):
            if any(elements[i][p] == elements[j][p] for p in range(1, 4)):
                found[i] = True
                found[j] = True
    return sorted(elements[i][0] for i in range(n) if found[i])
