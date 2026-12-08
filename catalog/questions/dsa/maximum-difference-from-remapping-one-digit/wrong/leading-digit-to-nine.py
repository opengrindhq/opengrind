def min_max_difference(num: int) -> int:
    # Wrong on purpose: the largest result always changes the leading digit to nine, even when it is nine already.
    digits = str(num)
    largest = int(digits.replace(digits[0], "9"))
    smallest = int(digits.replace(digits[0], "0"))
    return largest - smallest
