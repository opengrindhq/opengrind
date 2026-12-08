def number_of_steps(num: int) -> int:
    # Wrong on purpose: it counts the binary digits and ignores the subtractions for odd numbers.
    return num.bit_length()
