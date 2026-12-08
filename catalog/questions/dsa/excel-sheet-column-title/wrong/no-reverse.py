def convert_to_title(column_number: int) -> str:
    # Wrong on purpose: the letters are built least significant first and never flipped.
    letters = []
    n = column_number
    while n > 0:
        n -= 1
        letters.append(chr(ord("A") + n % 26))
        n //= 26
    return "".join(letters)
