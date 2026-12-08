def rotated_digits(n: int) -> int:
    # Wrong on purpose: every digit must be valid, but only the last digit is checked for a change.
    count = 0
    for x in range(1, n + 1):
        digits = str(x)
        if all(d in "0125689" for d in digits) and digits[-1] in "2569":
            count += 1
    return count
