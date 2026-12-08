def kth_largest_value(matrix: list[list[int]], k: int) -> int:
    # Wrong on purpose: the block above and to the left is never XORed back in.
    n = len(matrix[0])
    above = [0] * (n + 1)
    values = []
    for row in matrix:
        here = [0] * (n + 1)
        for j in range(1, n + 1):
            here[j] = above[j] ^ here[j - 1] ^ row[j - 1]
        values.extend(here[1:])
        above = here
    values.sort(reverse=True)
    return values[k - 1]
