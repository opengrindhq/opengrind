def count_repeating_digits(n: int) -> int:
    digits = str(n)
    repeats = 0
    for i in range(len(digits)):
        digit = digits[i]
        for j in range(i):
            if digits[j] == digit:
                repeats += 1
                break
    return repeats
