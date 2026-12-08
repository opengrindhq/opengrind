def profit_percent(cost: int) -> float:
    # Wrong on purpose: whole units are kept at each step, so the fractions are lost.
    marked = cost * 120 // 100
    sold = marked * 90 // 100
    return (sold - cost) * 100 / cost
