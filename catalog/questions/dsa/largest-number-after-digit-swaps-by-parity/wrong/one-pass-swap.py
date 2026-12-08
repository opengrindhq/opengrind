def largest_integer(num: int) -> int:
    # Wrong on purpose: a single left-to-right pass over neighbouring digits.
    digits = [int(d) for d in str(num)]
    for i in range(len(digits) - 1):
        if digits[i] % 2 == digits[i + 1] % 2 and digits[i] < digits[i + 1]:
            digits[i], digits[i + 1] = digits[i + 1], digits[i]
    return int("".join(map(str, digits)))
