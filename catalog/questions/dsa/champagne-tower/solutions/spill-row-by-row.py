def champagne_tower(poured: int, query_row: int, query_glass: int) -> float:
    inflow = [float(poured)]  # everything that arrives in each glass of row r
    for r in range(query_row):
        below = [0.0] * (r + 2)
        for c in range(r + 1):
            arrived = inflow[c]
            extra = max(0.0, arrived - 1.0)  # what the glass can't keep
            half = extra / 2
            below[c] += half
            below[c + 1] += half
        inflow = below
    return min(1.0, inflow[query_glass])
