def nth_without_nine(n: int) -> int:
    # Wrong on purpose: only the last digit is checked for a 9.
    count = 0
    x = 0
    while count < n:
        x += 1
        if x % 10 != 9:
            count += 1
    return x
