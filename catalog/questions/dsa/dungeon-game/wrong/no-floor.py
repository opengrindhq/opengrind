def calculate_minimum_h_p(dungeon: list[list[int]]) -> int:
    rows, cols = len(dungeon), len(dungeon[0])
    INF = float("inf")
    need = [[INF] * (cols + 1) for _ in range(rows + 1)]
    for i in range(rows - 1, -1, -1):
        for j in range(cols - 1, -1, -1):
            if i == rows - 1 and j == cols - 1:
                leave = 1
            else:
                leave = min(need[i + 1][j], need[i][j + 1])
            need[i][j] = leave - dungeon[i][j]
    return int(need[0][0])
