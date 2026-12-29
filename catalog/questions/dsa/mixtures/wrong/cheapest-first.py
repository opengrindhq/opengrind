def min_smoke(colors: list[int]) -> int:
    # Wrong on purpose: always make the merge that costs least right now.
    row = list(colors)
    total = 0
    while len(row) > 1:
        products = [row[i] * row[i + 1] for i in range(len(row) - 1)]
        smoke = min(products)
        at = products.index(smoke)
        left = row[at]
        right = row[at + 1]
        color = (left + right) % 100
        row[at:at + 2] = [color]
        total += smoke
    return total
