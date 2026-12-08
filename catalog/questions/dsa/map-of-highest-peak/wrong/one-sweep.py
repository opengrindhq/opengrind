def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: a single pass from the top left, so water below or to the right is never used.
    m, n = len(is_water), len(is_water[0])
    far = 10**9
    height = [[0 if is_water[i][j] == 1 else far for j in range(n)] for i in range(m)]
    for i in range(m):
        for j in range(n):
            if i > 0:
                height[i][j] = min(height[i][j], height[i - 1][j] + 1)
            if j > 0:
                height[i][j] = min(height[i][j], height[i][j - 1] + 1)
    return height
