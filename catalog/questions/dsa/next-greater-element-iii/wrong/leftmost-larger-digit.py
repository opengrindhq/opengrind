def next_greater_element(n: int) -> int:
    # Wrong on purpose: swaps the pivot with the first larger digit from the left, not the smallest larger one.
    digits = list(str(n))
    i = len(digits) - 2
    while i >= 0 and digits[i] >= digits[i + 1]:
        i -= 1
    if i < 0:
        return -1
    j = i + 1
    while digits[j] <= digits[i]:
        j += 1
    digits[i], digits[j] = digits[j], digits[i]
    digits[i + 1:] = digits[i + 1:][::-1]
    return int("".join(digits))
