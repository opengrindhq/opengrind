def first_repeated_digit(digits: str) -> int:
    for i in range(len(digits)):
        for j in range(i):
            if digits[j] == digits[i]:
                return int(digits[i])
    return -1
