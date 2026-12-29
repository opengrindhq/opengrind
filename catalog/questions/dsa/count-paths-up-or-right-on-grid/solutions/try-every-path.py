def count_paths(grid: list[str]) -> int:
    n = len(grid)
    last = n - 1
    MOD = 1000000007

    def walk(row, col):
        # How many ways to go on from this empty cell until the path stops.
        if col == last:
            return 1  # the rightmost column: the path stops here
        paths = 0
        if row > 0 and grid[row - 1][col] == '.':
            move = "up"
            paths += walk(row - 1, col)
        if grid[row][col + 1] == '.':
            move = "right"
            paths += walk(row, col + 1)
        return paths % MOD

    answer = 0
    for start in range(n):
        if grid[last][start] == '.':
            answer = (answer + walk(last, start)) % MOD
    return answer
