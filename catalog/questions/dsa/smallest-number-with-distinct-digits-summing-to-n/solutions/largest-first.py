def smallest_number_with_digit_sum(n: int) -> int:
    rest = n  # what the digits still have to add up to
    number = 0
    place = 1  # the next digit goes in front of the others, in this place
    for digit in range(9, 0, -1):
        if digit <= rest:
            number += digit * place
            place *= 10
            rest -= digit
    # Digits ran out before the total was reached, or no digit was taken at all.
    if rest > 0 or number == 0:
        return -1
    return number
