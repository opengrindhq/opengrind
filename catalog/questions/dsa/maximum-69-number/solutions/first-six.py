def maximum69_number(num: int) -> int:
    digits = list(str(num))
    for i, digit in enumerate(digits):
        if digit == "6":
            digits[i] = "9"
            break
    return int("".join(digits))
