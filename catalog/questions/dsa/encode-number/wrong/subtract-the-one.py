def encode_number(num: int) -> str:
    value = num + 1
    top = 1
    while top * 2 <= value:
        top *= 2
    return bin(value - top)[2:]
