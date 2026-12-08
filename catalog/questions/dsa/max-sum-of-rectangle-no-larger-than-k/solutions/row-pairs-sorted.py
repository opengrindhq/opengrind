from bisect import bisect_left, insort


def max_sum_submatrix(matrix: list[list[int]], k: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    best = None
    for top in range(rows):
        sums = [0] * cols
        for bottom in range(top, rows):
            # Each column's total between the two fixed rows.
            for c in range(cols):
                sums[c] += matrix[bottom][c]
            # Running totals across the columns, kept sorted. A run of columns from after
            # an earlier total to here has total running - earlier.
            prefixes = [0]
            running = 0
            for value in sums:
                running += value
                i = bisect_left(prefixes, running - k)
                if i < len(prefixes):
                    candidate = running - prefixes[i]
                    if best is None or candidate > best:
                        best = candidate
                insort(prefixes, running)
    return best
