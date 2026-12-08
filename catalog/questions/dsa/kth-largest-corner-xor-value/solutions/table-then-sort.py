def kth_largest_value(matrix: list[list[int]], k: int) -> int:
    n = len(matrix[0])
    above = [0] * (n + 1)  # corner values of the row above, shifted one column right
    values = []
    for row in matrix:
        here = [0] * (n + 1)
        for j in range(1, n + 1):
            # The XOR of the two neighbours cancels the block above-left; XOR that block back in once.
            here[j] = above[j] ^ here[j - 1] ^ above[j - 1] ^ row[j - 1]
        values.extend(here[1:])
        above = here
    values.sort(reverse=True)
    return values[k - 1]
