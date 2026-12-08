MOD = 12345


def construct_product_matrix(grid):
    m = len(grid[0])
    flat = [v % MOD for row in grid for v in row]
    total = len(flat)

    # prefix[k] is the product of flat[0..k-1]; suffix[k] is the product of flat[k..total-1].
    prefix = [1] * (total + 1)
    for k in range(total):
        prefix[k + 1] = prefix[k] * flat[k] % MOD
    suffix = [1] * (total + 1)
    for k in range(total - 1, -1, -1):
        suffix[k] = suffix[k + 1] * flat[k] % MOD

    answer = []
    for r in range(len(grid)):
        answer.append([prefix[r * m + c] * suffix[r * m + c + 1] % MOD for c in range(m)])
    return answer
