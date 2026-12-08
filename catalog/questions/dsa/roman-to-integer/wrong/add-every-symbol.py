def roman_to_int(s: str) -> int:
    # Wrong on purpose: every letter is added, so subtraction pairs are never honoured.
    values = {"I": 1, "V": 5, "X": 10, "L": 50, "C": 100, "D": 500, "M": 1000}
    return sum(values[letter] for letter in s)
