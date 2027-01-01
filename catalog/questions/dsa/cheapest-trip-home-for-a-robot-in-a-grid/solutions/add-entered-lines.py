def cheapest_trip_home(start_pos: list[int], home_pos: list[int], row_costs: list[int], col_costs: list[int]) -> int:
    row, col = start_pos
    home_row, home_col = home_pos
    total = 0
    # Walk straight home, paying for each line as we enter it. The start lines are never entered.
    while row != home_row or col != home_col:
        if row != home_row:
            row += 1 if home_row > row else -1
            paid = row_costs[row]
        else:
            col += 1 if home_col > col else -1
            paid = col_costs[col]
        total += paid
    return total
