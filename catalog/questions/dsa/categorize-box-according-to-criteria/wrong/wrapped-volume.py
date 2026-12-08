def categorize_box(length: int, width: int, height: int, mass: int) -> str:
    # Wrong on purpose: the volume is kept in 32 bits, so a large product wraps to a negative number.
    volume = length * width * height
    volume = (volume + 2**31) % 2**32 - 2**31
    bulky = max(length, width, height) >= 10_000 or volume >= 1_000_000_000
    heavy = mass >= 100
    if bulky and heavy:
        return "Both"
    if bulky:
        return "Bulky"
    if heavy:
        return "Heavy"
    return "Neither"
