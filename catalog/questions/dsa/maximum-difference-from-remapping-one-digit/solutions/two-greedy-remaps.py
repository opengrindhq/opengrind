def min_max_difference(num: int) -> int:
    digits = str(num)
    leading = digits[0]
    growing = ""  # the first digit below nine, once the loop meets it
    largest = smallest = ""
    for digit in digits:
        if growing == "" and digit != "9":
            growing = digit
        largest += "9" if digit == growing else digit
        smallest += "0" if digit == leading else digit
    return int(largest) - int(smallest)
