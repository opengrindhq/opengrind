def kth_largest_value(matrix: list[list[int]], k: int) -> int:
    # Wrong on purpose: the shared block is never XORed back in.
    n = len(matrix[0])
    above = [0] * (n + 1)
    values = []
    for row in matrix:
        here = [0] * (n + 1)
        for j in range(1, n + 1):
            up = above[j]
            left = here[j - 1]
            cell = row[j - 1]
            here[j] = up ^ left ^ cell
        values.extend(here[1:])
        above = here
    values.sort(reverse=True)
    return values[k - 1]
