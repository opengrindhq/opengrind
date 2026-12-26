def find_the_prefix_common_array(a: list[int], b: list[int]) -> list[int]:
    n = len(a)
    in_a = [False] * (n + 1)  # in_a[v]: a has shown v so far
    in_b = [False] * (n + 1)
    common = 0
    result = []
    for i in range(n):
        x, y = a[i], b[i]
        in_a[x] = True
        in_b[y] = True
        added = 0
        if x == y:
            added = 1  # one value, so it counts once
        else:
            if in_b[x]:
                added += 1
            if in_a[y]:
                added += 1
        common += added
        result.append(common)
    return result
