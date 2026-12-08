def tiling_rectangle(n: int, m: int) -> int:
    # Wrong on purpose: at the lowest, leftmost gap, the largest square that fits is placed, and never reconsidered.
    height = [0] * m
    count = 0
    while True:
        x = 0
        for c in range(1, m):
            if height[c] < height[x]:
                x = c
        y = height[x]
        if y == n:
            return count
        run = 0
        while x + run < m and height[x + run] == y:
            run += 1
        side = min(run, n - y)
        for c in range(x, x + side):
            height[c] += side
        count += 1
