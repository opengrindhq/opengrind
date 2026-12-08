def plus_one(digits):
    number = int("".join(str(digit) for digit in digits)) + 1
    return [int(char) for char in str(number)]
