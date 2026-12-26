def count_arrangements(a: int, b: int, c: int) -> int:
    # ways[x][y][z][t]: good rows using x A's, y B's and z C's that end with type t (0 = A, 1 = B, 2 = C).
    ways = [[[[0, 0, 0] for _ in range(c + 1)] for _ in range(b + 1)] for _ in range(a + 1)]
    for x in range(a + 1):
        for y in range(b + 1):
            for z in range(c + 1):
                if x > 0:
                    start = 1 if (x, y, z) == (1, 0, 0) else 0
                    ways[x][y][z][0] = ways[x - 1][y][z][1] + ways[x - 1][y][z][2] + start
                if y > 0:
                    start = 1 if (x, y, z) == (0, 1, 0) else 0
                    ways[x][y][z][1] = ways[x][y - 1][z][0] + ways[x][y - 1][z][2] + start
                if z > 0:
                    start = 1 if (x, y, z) == (0, 0, 1) else 0
                    ways[x][y][z][2] = ways[x][y][z - 1][0] + ways[x][y][z - 1][1] + start
    return sum(ways[a][b][c])
