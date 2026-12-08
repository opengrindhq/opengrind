def maximum_swap(num: int) -> int:
    digits = list(str(num))
    best = num
    for i in range(len(digits)):
        for j in range(i + 1, len(digits)):
            digits[i], digits[j] = digits[j], digits[i]
            best = max(best, int("".join(digits)))
            digits[i], digits[j] = digits[j], digits[i]
    return best
