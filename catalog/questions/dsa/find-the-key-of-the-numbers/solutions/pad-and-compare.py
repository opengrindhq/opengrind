def generate_key(num1: int, num2: int, num3: int) -> int:
    padded = [str(num).zfill(4) for num in (num1, num2, num3)]
    key = ""
    for column in range(4):
        digits = [text[column] for text in padded]
        smallest = min(digits)
        key += smallest
    # Reading the text as an integer drops the zeros at its front.
    return int(key)
