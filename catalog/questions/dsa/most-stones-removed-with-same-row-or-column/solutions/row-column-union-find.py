def remove_stones(stones: list[list[int]]) -> int:
    parent = {}

    def find(line):
        parent.setdefault(line, line)
        while parent[line] != line:
            parent[line] = parent[parent[line]]  # halve the path as we go
            line = parent[line]
        return line

    for x, y in stones:
        # Row 3 is "r3" and column 3 is "c3", so the two never mix.
        row, col = f"r{x}", f"c{y}"
        root_row, root_col = find(row), find(col)
        if root_row != root_col:
            parent[root_row] = root_col

    roots = [line for line in parent if parent[line] == line]
    groups = len(roots)
    return len(stones) - groups
