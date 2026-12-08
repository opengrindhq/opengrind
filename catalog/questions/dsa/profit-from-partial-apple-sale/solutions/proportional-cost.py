def profit_from_partial_sale(x: int, y: int, k: int, p: int) -> float:
    # The k kilos cost k / x of the total, and the profit is p percent of that.
    return k * y * p / (100 * x)
