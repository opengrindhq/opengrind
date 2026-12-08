MOD = 10**9 + 7


def find_paths(m, n, max_move, start_row, start_column):
    def walk(r, c, moves_left):
        total = 0
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if not (0 <= nr < m and 0 <= nc < n):
                total += 1
            elif moves_left > 1:
                total += walk(nr, nc, moves_left - 1)
        return total

    if max_move == 0:
        return 0
    return walk(start_row, start_column, max_move) % MOD
