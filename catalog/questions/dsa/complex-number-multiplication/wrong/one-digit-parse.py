def complex_number_multiply(num1: str, num2: str) -> str:
    a, b = parts(num1)
    c, d = parts(num2)
    real = a * c - b * d
    imag = a * d + b * c
    return f"{real}+{imag}i"


def parts(text: str) -> tuple[int, int]:
    # Assumes the real part is a single digit and the imaginary part starts two places in.
    return int(text[:1]), int(text[2:-1])
