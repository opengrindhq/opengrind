def kth_largest_value(matrix: list[list[int]], k: int) -> int:
    n = len(matrix[0])
    above = [0] * (n + 1)  # corner values of the row above, shifted one column right
    values = []
    for row in matrix:
        here = [0] * (n + 1)
        for j in range(1, n + 1):
            up = above[j]
            left = here[j - 1]
            shared = above[j - 1]  # the block inside both rectangles
            cell = row[j - 1]
            # up ^ left cancels the shared block, so XOR it back in once.
            here[j] = up ^ left ^ shared ^ cell
        values.extend(here[1:])
        above = here
    values.sort(reverse=True)
    return values[k - 1]
