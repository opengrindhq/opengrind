MOD = 10**9 + 7
MOVES = {"down": (1, 0), "up": (-1, 0), "right": (0, 1), "left": (0, -1)}


def find_paths(m, n, max_move, start_row, start_column):
    def walk(r, c, moves_left):
        exits = 0  # moves from this cell that leave the grid: each ends one path
        onward = 0  # paths that stay on now and leave on a later move
        for way in MOVES:
            dr, dc = MOVES[way]
            nr, nc = r + dr, c + dc
            if not (0 <= nr < m and 0 <= nc < n):
                exits += 1
            elif moves_left > 1:
                onward += walk(nr, nc, moves_left - 1)
        total = (exits + onward) % MOD
        return total

    if max_move == 0:
        return 0
    answer = walk(start_row, start_column, max_move)
    return answer
