def profit_from_partial_sale(x: int, y: int, k: int, p: int) -> float:
    # Wrong on purpose: the cost per kilogram is cut to whole Rs before multiplying.
    cost_per_kg = y // x
    return k * cost_per_kg * p / 100
