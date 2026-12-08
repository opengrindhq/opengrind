def sequential_digits(low: int, high: int) -> list[int]:
    # Wrong on purpose: candidates are grouped by first digit and never sorted by value.
    result = []
    for first in range(1, 10):
        for length in range(1, 10):
            last = first + length - 1
            if last > 9:
                break
            number = 0
            for digit in range(first, last + 1):
                number = number * 10 + digit
            if low <= number <= high:
                result.append(number)
    return result
