def shared_property_ids(elements: list[list[int]]) -> list[int]:
    n = len(elements)
    found = [False] * n
    for i in range(n):
        for j in range(i + 1, n):
            for p in range(3):
                mine = elements[i][p + 1]
                theirs = elements[j][p + 1]
                if mine == theirs:
                    found[i] = True
                    found[j] = True
                    break
    return sorted(elements[i][0] for i in range(n) if found[i])
