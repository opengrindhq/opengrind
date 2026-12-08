def champagne_tower(poured: int, query_row: int, query_glass: int) -> float:
    inflow = [float(poured)]
    for _ in range(query_row):
        outflow = [0.0] * (len(inflow) + 1)
        for c, amount in enumerate(inflow):
            half = max(0.0, amount - 1.0) / 2
            outflow[c] += half
            outflow[c + 1] += half
        inflow = outflow
    return min(1.0, inflow[query_glass])
