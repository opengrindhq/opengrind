def shortest_way(source: str, target: str) -> int:
    m = len(target)
    none = m + 1  # more pieces than any real answer: no way found
    rest = [none] * m + [0]  # rest[k]: the fewest pieces for target[k:]
    for start in range(m - 1, -1, -1):
        end = start
        for ch in source:
            if end < m and ch == target[end]:
                end += 1
                rest[start] = min(rest[start], 1 + rest[end])
    return rest[0] if rest[0] < none else -1
