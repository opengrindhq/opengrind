def convert_to_title(column_number: int) -> str:
    # Wrong on purpose: maps each remainder straight to a letter, so a multiple of 26 gives a symbol.
    letters = []
    n = column_number
    while n > 0:
        letters.append(chr(ord("A") + n % 26 - 1))
        n //= 26
    return "".join(reversed(letters))
