class ComplexNumber:
    def __init__(self, real: int, imag: int):
        self.real = real
        self.imag = imag

    def plus(self, real: int, imag: int) -> None:
        self.real += real
        self.imag += imag

    def multiply(self, real: int, imag: int) -> None:
        # Wrong on purpose: the second line reads the new real part, not the old one.
        self.real = self.real * real - self.imag * imag
        self.imag = self.real * imag + self.imag * real

    def print(self) -> str:
        return f'{self.real} + i{self.imag}'
