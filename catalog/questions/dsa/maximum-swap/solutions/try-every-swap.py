def maximum_swap(num: int) -> int:
    digits = list(str(num))
    best = num
    for i in range(len(digits)):
        for j in range(i + 1, len(digits)):
            digits[i], digits[j] = digits[j], digits[i]
            made = int("".join(digits))
            best = max(best, made)
            digits[i], digits[j] = digits[j], digits[i]  # put them back for the next pair
    return best
