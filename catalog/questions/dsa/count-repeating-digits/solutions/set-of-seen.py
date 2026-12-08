def count_repeating_digits(n: int) -> int:
    seen = set()
    repeats = 0
    for digit in str(n):
        if digit in seen:
            repeats += 1
        else:
            seen.add(digit)
    return repeats
