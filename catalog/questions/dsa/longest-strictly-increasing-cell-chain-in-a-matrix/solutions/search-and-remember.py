def max_increasing_cells(mat: list[list[int]]) -> int:
    rows, cols = len(mat), len(mat[0])
    chain = [[0] * cols for _ in range(rows)]  # longest chain starting at each cell, 0 until it is worked out

    def longest_from(r, c):
        if chain[r][c]:
            return chain[r][c]
        jumps = [(r, other) for other in range(cols) if mat[r][other] > mat[r][c]]
        jumps += [(other, c) for other in range(rows) if mat[other][c] > mat[r][c]]
        best_next = 0
        for next_r, next_c in jumps:
            best_next = max(best_next, longest_from(next_r, next_c))
        length = 1 + best_next
        chain[r][c] = length
        return length

    answer = 0
    for r in range(rows):
        for c in range(cols):
            answer = max(answer, longest_from(r, c))
    return answer
