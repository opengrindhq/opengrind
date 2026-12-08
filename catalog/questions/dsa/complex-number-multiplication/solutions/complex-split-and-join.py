def complex_number_multiply(num1: str, num2: str) -> str:
    a, b = parts(num1)
    c, d = parts(num2)
    return f"{a * c - b * d}+{a * d + b * c}i"


def parts(text: str) -> tuple[int, int]:
    real, imag = text[:-1].split("+")
    return int(real), int(imag)
