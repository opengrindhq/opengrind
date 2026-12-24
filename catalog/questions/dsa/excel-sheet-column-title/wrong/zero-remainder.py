def convert_to_title(column_number: int) -> str:
    # Wrong on purpose: divides the column number itself, so a remainder of zero gives a symbol.
    letters = []
    n = column_number
    while n > 0:
        rows = n // 26
        place = n % 26
        letter = chr(ord("A") + place - 1)
        letters.append(letter)
        n = rows
    return "".join(reversed(letters))
