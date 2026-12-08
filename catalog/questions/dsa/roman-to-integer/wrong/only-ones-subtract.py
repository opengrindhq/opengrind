def roman_to_int(s: str) -> int:
    # Wrong on purpose: the subtraction rule is only applied to I.
    values = {"I": 1, "V": 5, "X": 10, "L": 50, "C": 100, "D": 500, "M": 1000}
    total = 0
    for i, letter in enumerate(s):
        value = values[letter]
        if letter == "I" and i + 1 < len(s) and value < values[s[i + 1]]:
            total -= value
        else:
            total += value
    return total
