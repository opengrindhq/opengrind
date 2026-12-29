def min_rounding_error(prices: list[str], target: int) -> str:
    # Wrong on purpose: round up the prices with the smallest fractions first.
    floor_sum = 0
    fracs = []
    for p in prices:
        whole, dec = p.split(".")
        units = int(whole) * 1000 + int(dec)
        floor = units // 1000
        frac = units % 1000
        floor_sum += floor
        if frac:
            fracs.append(frac)
    k = target - floor_sum
    if k < 0 or k > len(fracs):
        return "-1"
    fracs.sort()
    ups = [1000 - down for down in fracs]
    total = sum(fracs)
    for i in range(k):
        down = fracs[i]
        up = ups[i]
        total += up - down
    return f"{total // 1000}.{total % 1000:03d}"
