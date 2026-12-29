def min_rounding_error(prices: list[str], target: int) -> str:
    # Count in thousandths, so every error is a whole number.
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
    # Each price that goes up instead of down adds 1 to the sum, so exactly k must go up.
    k = target - floor_sum
    if k < 0 or k > len(fracs):
        return "-1"
    fracs.sort(reverse=True)
    total = sum(fracs)
    for i in range(k):
        down = fracs[i]
        up = 1000 - down
        # Going up swaps the error of going down for the error of going up.
        total += up - down
    return f"{total // 1000}.{total % 1000:03d}"
