def count_islands(n, m, positions):
    parent = {}

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    islands = 0
    answers = []
    for r, c in positions:
        cell = r * m + c
        if cell not in parent:
            parent[cell] = cell
            joins = 0
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < n and 0 <= nc < m:
                    other = nr * m + nc
                    if other in parent:
                        a, b = find(cell), find(other)
                        if a != b:
                            parent[a] = b
                            joins += 1
            islands += 1 - joins
        answers.append(islands)
    return answers
