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
            # Earlier running totals, kept sorted. A run of columns from after an earlier
            # total to here has total running - earlier. 0 is the start, before any column.
            prefixes = [0]
            running = 0
            for right in range(cols):
                running += sums[right]
                need = running - k  # a smaller earlier total would leave more than k
                i = bisect_left(prefixes, need)  # the first earlier total that is at least need
                # None: every rectangle ending at this column is above k.
                candidate = running - prefixes[i] if i < len(prefixes) else None
                if candidate is not None and (best is None or candidate > best):
                    best = candidate
                insort(prefixes, running)
    return best
