def queens_attack_the_king(queens: list[list[int]], king: list[int]) -> list[list[int]]:
    # Wrong on purpose: reports every queen on a row, column or diagonal, without checking for a queen in between.
    kx, ky = king
    lined_up = []
    for x, y in queens:
        rows_away, cols_away = abs(x - kx), abs(y - ky)
        if rows_away == 0 or cols_away == 0 or rows_away == cols_away:
            lined_up.append([x, y])
    return lined_up
