def sequential_digits(low: int, high: int) -> list[int]:
    result = []
    for number in range(low, high + 1):
        digits = [int(d) for d in str(number)]
        if all(digits[i + 1] == digits[i] + 1 for i in range(len(digits) - 1)):
            result.append(number)
    return result
