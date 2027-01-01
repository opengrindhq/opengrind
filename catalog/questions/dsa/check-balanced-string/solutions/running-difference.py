def is_balanced(num: str) -> bool:
    difference = 0  # even total minus odd total, so far
    for position, char in enumerate(num):
        digit = int(char)
        change = digit if position % 2 == 0 else -digit
        difference += change
    return difference == 0
