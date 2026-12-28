def smallest_number(num: int) -> int:
    if num == 0:
        return 0
    written = str(abs(num))
    digits = "".join(sorted(written))
    if num < 0:
        # The bigger the size of a negative number, the smaller its value.
        digits = digits[::-1]
    else:
        first = 0
        lead = digits[first]
        while lead == "0":  # a zero can't lead
            first += 1
            lead = digits[first]
        digits = lead + digits[:first] + digits[first + 1:]
    size = 0
    place = 10 ** (len(digits) - 1)
    for digit in digits:
        worth = int(digit) * place
        size += worth
        place //= 10
    return -size if num < 0 else size
