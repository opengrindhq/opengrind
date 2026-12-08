def queens_attack_the_king(queens: list[list[int]], king: list[int]) -> list[list[int]]:
    # Wrong on purpose: reports every queen on a row, column or diagonal, without checking for a queen in between.
    kx, ky = king
    return [[x, y] for x, y in queens if x == kx or y == ky or abs(x - kx) == abs(y - ky)]
