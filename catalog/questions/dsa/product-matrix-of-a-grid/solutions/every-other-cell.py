MOD = 12345


def construct_product_matrix(grid):
    n, m = len(grid), len(grid[0])
    size = n * m
    flat = [v % MOD for row in grid for v in row]

    answer = [[0] * m for _ in range(n)]
    for k in range(size):
        r, c = k // m, k % m
        product = 1
        for j in range(size):
            if j != k:
                product = product * flat[j] % MOD
        answer[r][c] = product
    return answer
