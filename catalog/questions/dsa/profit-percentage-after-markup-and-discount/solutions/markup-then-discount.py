def profit_percent(cost: int) -> float:
    marked = cost * 120 / 100
    sold = marked * 90 / 100
    return (sold - cost) / cost * 100
