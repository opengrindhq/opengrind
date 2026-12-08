def next_greater_element(n: int) -> int:
    digits = list(str(n))
    # The pivot: the rightmost place that is smaller than the digit after it.
    i = len(digits) - 2
    while i >= 0 and digits[i] >= digits[i + 1]:
        i -= 1
    if i < 0:
        return -1
    # The tail is in decreasing order, so the last digit still bigger than the pivot is the smallest such one.
    j = len(digits) - 1
    while digits[j] <= digits[i]:
        j -= 1
    digits[i], digits[j] = digits[j], digits[i]
    digits[i + 1:] = digits[i + 1:][::-1]
    result = int("".join(digits))
    return result if result <= 2**31 - 1 else -1
