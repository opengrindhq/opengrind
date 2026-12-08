def confusing_number(n: int) -> bool:
    flipped = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    digits = str(n)
    if any(d not in flipped for d in digits):
        return False
    turned = "".join(flipped[d] for d in reversed(digits))
    if turned.startswith("0"):
        return False
    return turned != digits
