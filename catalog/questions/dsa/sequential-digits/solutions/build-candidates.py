def sequential_digits(low: int, high: int) -> list[int]:
    result = []
    # A candidate is fixed by its length and its first digit. Both go up in this loop, so the
    # result comes out in increasing order without sorting.
    for length in range(1, 10):
        for first in range(1, 10):
            last = first + length - 1
            if last > 9:
                break
            number = 0
            for digit in range(first, last + 1):
                number = number * 10 + digit
            if low <= number <= high:
                result.append(number)
    return result
