def tiling_rectangle(n: int, m: int) -> int:
    height = [0] * m
    best = [n * m + 1]

    def search(count: int) -> None:
        if count >= best[0]:
            return
        x = 0
        for c in range(1, m):
            if height[c] < height[x]:
                x = c
        y = height[x]
        if y == n:
            best[0] = count
            return
        run = 0
        while x + run < m and height[x + run] == y:
            run += 1
        for side in range(min(run, n - y), 0, -1):
            for c in range(x, x + side):
                height[c] += side
            search(count + 1)
            for c in range(x, x + side):
                height[c] -= side

    search(0)
    return best[0]
