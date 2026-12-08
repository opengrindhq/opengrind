def max_usable_pens(n: int, r: int, k: int, c: int) -> int:
    # Wrong on purpose: counts the recycling money but keeps every pen available for a refill.
    return min(n, (r + n * k) // c)
