def digit_complement(n: int) -> int:
    text = str(n)
    new_digits = []
    for ch in text:
        digit = int(ch)
        mapped = 9 - digit
        new_digits.append(str(mapped))
    return int("".join(new_digits))
