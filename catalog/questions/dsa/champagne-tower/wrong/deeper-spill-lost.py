def champagne_tower(poured: int, query_row: int, query_glass: int) -> float:
    # Wrong on purpose: only the top glass passes its spill on; every lower glass drops its spill.
    inflow = [float(poured)]
    for r in range(query_row):
        outflow = [0.0] * (len(inflow) + 1)
        for c, amount in enumerate(inflow):
            if r == 0:
                half = max(0.0, amount - 1.0) / 2
                outflow[c] += half
                outflow[c + 1] += half
        inflow = outflow
    return min(1.0, inflow[query_glass])
