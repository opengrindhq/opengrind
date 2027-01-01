def is_balanced(num: str) -> bool:
    even_digits = []
    odd_digits = []
    for position, char in enumerate(num):
        digit = int(char)
        if position % 2 == 0:
            even_digits.append(digit)
        else:
            odd_digits.append(digit)
    even_total = sum(even_digits)
    odd_total = sum(odd_digits)
    return even_total == odd_total
