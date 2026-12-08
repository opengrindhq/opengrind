def knight_probability(n: int, k: int, row: int, column: int) -> float:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    # Wrong on purpose: the first jump's share is reused for every later jump, as if the knight never moved.
    first = sum(1 for dr, dc in moves if 0 <= row + dr < n and 0 <= column + dc < n) / 8
    return first ** k
