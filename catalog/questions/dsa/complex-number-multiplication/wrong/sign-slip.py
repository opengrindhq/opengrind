def complex_number_multiply(num1: str, num2: str) -> str:
    a, b = parts(num1)
    c, d = parts(num2)
    ac = a * c
    ad = a * d
    bc = b * c
    bd = b * d
    # Adds bd as if i * i were 1.
    real_sum = ac + bd
    imag_sum = ad + bc
    return f"{real_sum}+{imag_sum}i"


def parts(text: str) -> tuple[int, int]:
    halves = text[:-1].split("+")
    real_text = halves[0]
    real = int(real_text)
    imag_text = halves[1]
    imag = int(imag_text)
    return real, imag
