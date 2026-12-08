def remove_stones(stones: list[list[int]]) -> int:
    parent = {}

    def find(key):
        parent.setdefault(key, key)
        while parent[key] != key:
            parent[key] = parent[parent[key]]
            key = parent[key]
        return key

    for x, y in stones:
        row, col = find(("row", x)), find(("col", y))
        if row != col:
            parent[row] = col

    groups = len({find(key) for key in list(parent)})
    return len(stones) - groups
