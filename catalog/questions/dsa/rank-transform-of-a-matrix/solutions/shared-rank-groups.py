def matrix_rank_transform(matrix: list[list[int]]) -> list[list[int]]:
    m, n = len(matrix), len(matrix[0])
    cells = sorted((matrix[r][c], r, c) for r in range(m) for c in range(n))
    # Nodes 0..m-1 are rows, m..m+n-1 are columns.
    parent = list(range(m + n))
    last_rank = [0] * (m + n)
    answer = [[0] * n for _ in range(m)]

    def root_of(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    start = 0
    while start < len(cells):
        value = cells[start][0]
        end = start
        while end < len(cells) and cells[end][0] == value:
            end += 1
        group = cells[start:end]
        # Equal cells in one row or column must share a rank, so each cell joins its row to its column.
        for _, r, c in group:
            parent[root_of(r)] = root_of(m + c)
        # For each group, the largest rank used so far in any of its rows and columns.
        best: dict[int, int] = {}
        for _, r, c in group:
            root = root_of(r)
            best[root] = max(best.get(root, 0), last_rank[r], last_rank[m + c])
        for _, r, c in group:
            bar = best[root_of(r)]
            new_rank = bar + 1
            answer[r][c] = new_rank
            last_rank[r] = new_rank
            last_rank[m + c] = new_rank
        # Undo the joins: the next value makes its own.
        for _, r, c in group:
            parent[r] = r
            parent[m + c] = m + c
        start = end
    return answer
