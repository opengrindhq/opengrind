def connected_queries(positions: list[int], threshold: int, queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: compares only neighbours in the order given, without sorting.
    comp = [0] * len(positions)
    for i in range(1, len(positions)):
        comp[i] = comp[i - 1] if abs(positions[i] - positions[i - 1]) <= threshold else comp[i - 1] + 1
    return [comp[a] == comp[b] for a, b in queries]
