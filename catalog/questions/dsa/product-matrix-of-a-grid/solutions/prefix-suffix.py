MOD = 12345


def construct_product_matrix(grid):
    n, m = len(grid), len(grid[0])
    size = n * m
    flat = [v % MOD for row in grid for v in row]

    # prefix[k] is the product of the k values before position k, modulo MOD.
    prefix = [1] * (size + 1)
    for i in range(size):
        end = i + 1
        left = prefix[i] * flat[i]
        prefix[end] = left % MOD

    # suffix[k] is the product of the values from position k to the end, modulo MOD.
    suffix = [1] * (size + 1)
    for j in range(size - 1, -1, -1):
        start = j + 1
        right = suffix[start] * flat[j]
        suffix[j] = right % MOD

    answer = [[0] * m for _ in range(n)]
    for k in range(size):
        r, c = k // m, k % m
        before, after = prefix[k], suffix[k + 1]
        product = before * after
        answer[r][c] = product % MOD
    return answer
