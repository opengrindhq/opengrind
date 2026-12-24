def knight_probability(n: int, k: int, row: int, column: int) -> float:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]

    def stay_chance(r: int, c: int, jumps_left: int) -> float:
        if jumps_left == 0:
            return 1.0
        total = 0.0
        for dr, dc in moves:
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < n:
                total += stay_chance(nr, nc, jumps_left - 1)
        return total / 8

    answer = stay_chance(row, column, k)
    return answer
