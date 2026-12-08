def rotated_digits(n: int) -> int:
    # Wrong on purpose: one digit that turns into another is enough, and the rest of the digits are never checked.
    count = 0
    for x in range(1, n + 1):
        if any(d in "2569" for d in str(x)):
            count += 1
    return count
