def champagne_tower(poured: int, query_row: int, query_glass: int) -> float:
    # Wrong on purpose: each glass's whole spill goes to the glass below on its left.
    inflow = [float(poured)]
    for _ in range(query_row):
        outflow = [0.0] * (len(inflow) + 1)
        for c, amount in enumerate(inflow):
            outflow[c] += max(0.0, amount - 1.0)
        inflow = outflow
    return min(1.0, inflow[query_glass])
