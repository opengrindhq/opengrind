def complex_number_multiply(num1: str, num2: str) -> str:
    a, b = parts(num1)
    c, d = parts(num2)
    ac = a * c
    ad = a * d
    bc = b * c
    bd = b * d
    real_sum = ac - bd
    imag_sum = ad + bc
    return f"{real_sum}+{imag_sum}i"


def parts(text: str) -> tuple[int, int]:
    # Assumes the real part is one character, so the imaginary part starts at position 2.
    real_text = text[:1]
    real = int(real_text)
    imag_text = text[2:-1]
    imag = int(imag_text)
    return real, imag
