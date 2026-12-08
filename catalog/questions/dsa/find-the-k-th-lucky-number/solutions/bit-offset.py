def kth_lucky_number(k: int) -> str:
    bits = bin(k + 1)[3:]
    return bits.translate(str.maketrans('01', '47'))
