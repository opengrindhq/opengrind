def num_dup_digits_at_most_n(n: int) -> int:
    repeats = 0
    for number in range(1, n + 1):
        digits = str(number)
        if len(set(digits)) < len(digits):
            repeats += 1
            repeat = number  # a digit is there twice: this number counts
    return repeats
