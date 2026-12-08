def minimum_sum(num: int) -> int:
    digits = sorted(str(num))
    # The two smallest digits take the tens places and the two largest take the units places.
    tens = int(digits[0]) + int(digits[1])
    units = int(digits[2]) + int(digits[3])
    return tens * 10 + units
