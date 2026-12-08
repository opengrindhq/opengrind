def categorize_box(length: int, width: int, height: int, mass: int) -> str:
    # Wrong on purpose: a mass of exactly 100 is not treated as heavy.
    bulky = max(length, width, height) >= 10_000 or length * width * height >= 1_000_000_000
    heavy = mass > 100
    if bulky and heavy:
        return "Both"
    if bulky:
        return "Bulky"
    if heavy:
        return "Heavy"
    return "Neither"
