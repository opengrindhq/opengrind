def count_numbers_with_unique_digits(n: int) -> int:
    # Wrong on purpose: only digits side by side are compared, so a repeat further apart slips through.
    count = 0
    for x in range(10 ** n):
        digits = str(x)
        if all(digits[i] != digits[i + 1] for i in range(len(digits) - 1)):
            count += 1
    return count
