def roman_to_int(s: str) -> int:
    values = {"I": 1, "V": 5, "X": 10, "L": 50, "C": 100, "D": 500, "M": 1000}
    total = 0
    for i, letter in enumerate(s):
        value = values[letter]
        after = values[s[i + 1]] if i + 1 < len(s) else 0  # nothing follows the last letter
        change = -value if value < after else value
        total += change
    return total
