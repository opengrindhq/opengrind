def split_num(num: int) -> int:
    digits = sorted(str(num))
    first = int("".join(digits[0::2]))
    second = int("".join(digits[1::2]))
    return first + second
