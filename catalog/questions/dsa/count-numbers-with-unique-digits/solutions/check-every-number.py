def count_numbers_with_unique_digits(n: int) -> int:
    count = 0
    for x in range(10 ** n):
        digits = str(x)
        if len(set(digits)) == len(digits):
            count += 1
        else:
            repeat = x  # a digit is there twice: x is not counted
    return count
