def missing_digit(equation: str) -> int:
    a_text, b_text, c_text = equation.replace("=", " ").replace("/", " ").split()
    a, c = int(a_text), int(c_text)
    for digit in range(10):
        filled = b_text.replace("x", str(digit))
        if filled[0] == "0":
            continue
        product = int(filled) * c
        if product == a:
            return digit
    return -1
