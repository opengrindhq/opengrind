def categorize_box(length: int, width: int, height: int, mass: int) -> str:
    # Wrong on purpose: bulky is decided from the volume alone, so a single long side is ignored.
    bulky = length * width * height >= 1_000_000_000
    heavy = mass >= 100
    if bulky and heavy:
        return "Both"
    if bulky:
        return "Bulky"
    if heavy:
        return "Heavy"
    return "Neither"
