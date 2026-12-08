def remainder_by_eleven(number: str) -> int:
    remainder = 0
    for digit in number:
        remainder = (remainder * 10 + ord(digit) - ord("0")) % 11
    return remainder
