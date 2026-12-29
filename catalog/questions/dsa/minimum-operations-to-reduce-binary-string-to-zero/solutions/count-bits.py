def min_operations(s: str) -> int:
    first = s.find('1')  # the digits before it are leading zeros
    if first == -1:
        return 0
    ones = 0
    halvings = 0
    for i in range(first, len(s)):
        digit = s[i]
        if digit == '1':
            ones += 1  # cleared by one subtraction
        halvings = i - first  # every digit after the first 1 is halved away
    return ones + halvings
