def maximum_swap(num: int) -> int:
    # Wrong on purpose: takes the biggest digit from anywhere in the number, even from in front.
    digits = list(str(num))
    biggest = max(digits)
    for i, d in enumerate(digits):
        if d < biggest:
            j = len(digits) - 1 - digits[::-1].index(biggest)
            digits[i], digits[j] = digits[j], digits[i]
            return int("".join(digits))
    return num
