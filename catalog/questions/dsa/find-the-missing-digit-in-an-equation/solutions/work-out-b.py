def missing_digit(equation: str) -> int:
    a_text, b_text, c_text = equation.replace("=", " ").replace("/", " ").split()
    b = int(a_text) // int(c_text)
    b_digits = str(b)
    for place in range(len(b_text)):
        if b_text[place] == "x":
            return int(b_digits[place])
    return -1
