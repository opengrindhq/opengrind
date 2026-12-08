def min_rounding_error(prices: list[str], target: int) -> str:
    # Wrong on purpose: round up the prices with the smallest fractions first.
    floor_sum = 0
    fracs = []
    for p in prices:
        whole, dec = p.split(".")
        units = int(whole) * 1000 + int(dec)
        floor_sum += units // 1000
        if units % 1000:
            fracs.append(units % 1000)
    k = target - floor_sum
    if k < 0 or k > len(fracs):
        return '-1'
    fracs.sort()
    total = sum(fracs)
    for f in fracs[:k]:
        total += 1000 - 2 * f
    return f"{total // 1000}.{total % 1000:03d}"
