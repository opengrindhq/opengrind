def generate_key(num1: int, num2: int, num3: int) -> int:
    # Wrong on purpose: pads each number on the right, so the digits no longer line up by place.
    padded = [str(num).ljust(4, "0") for num in (num1, num2, num3)]
    key = ""
    for column in range(4):
        digits = [text[column] for text in padded]
        smallest = min(digits)
        key += smallest
    return int(key)
