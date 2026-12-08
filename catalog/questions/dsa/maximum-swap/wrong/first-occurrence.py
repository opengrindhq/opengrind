def maximum_swap(num: int) -> int:
    # Wrong on purpose: swaps with the first copy of the biggest later digit.
    digits = list(str(num))
    for i, d in enumerate(digits):
        later = digits[i + 1:]
        if later and max(later) > d:
            j = digits.index(max(later), i + 1)
            digits[i], digits[j] = digits[j], digits[i]
            return int("".join(digits))
    return num
