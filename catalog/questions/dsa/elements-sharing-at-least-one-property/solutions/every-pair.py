def shared_property_ids(elements: list[list[int]]) -> list[int]:
    n = len(elements)
    found = [False] * n
    for i in range(n - 1):
        for j in range(i + 1, n):
            a = elements[i]
            b = elements[j]
            for p in range(1, 4):
                if a[p] == b[p]:
                    found[i] = True
                    found[j] = True
                    break
    return sorted(elements[i][0] for i in range(n) if found[i])
