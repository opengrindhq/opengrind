def count_numbers_with_unique_digits(n: int) -> int:
    # Wrong on purpose: the range stops one short of the largest number.
    count = 0
    for x in range(10 ** n - 1):
        digits = str(x)
        if len(set(digits)) == len(digits):
            count += 1
    return count
