def smallest_number(num: int) -> int:
    # Wrong on purpose: the positive rule is applied to negative numbers too.
    if num == 0:
        return 0
    digits = "".join(sorted(str(abs(num))))
    first = 0
    lead = digits[first]
    while lead == "0":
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
