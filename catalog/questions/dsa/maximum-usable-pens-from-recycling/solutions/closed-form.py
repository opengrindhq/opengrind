def max_usable_pens(n: int, r: int, k: int, c: int) -> int:
    # Refilling m pens and recycling the rest needs r + (n - m) * k >= m * c, which is m * (c + k) <= r + n * k.
    return min(n, (r + n * k) // (c + k))
