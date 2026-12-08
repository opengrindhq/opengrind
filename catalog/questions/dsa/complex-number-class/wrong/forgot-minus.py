class ComplexNumber:
    def __init__(self, real: int, imag: int):
        self.real = real
        self.imag = imag

    def plus(self, real: int, imag: int) -> None:
        self.real += real
        self.imag += imag

    def multiply(self, real: int, imag: int) -> None:
        # Wrong on purpose: the real part adds the imaginary products instead of subtracting them.
        new_real = self.real * real + self.imag * imag
        new_imag = self.real * imag + self.imag * real
        self.real, self.imag = new_real, new_imag

    def print(self) -> str:
        return f'{self.real} + i{self.imag}'
