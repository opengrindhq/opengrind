def kth_lucky_number(k: int) -> str:
    place = k + 1
    digits = []
    while place > 1:
        digit = "7" if place % 2 == 1 else "4"
        digits.append(digit)
        place //= 2
    digits.reverse()
    return "".join(digits)
