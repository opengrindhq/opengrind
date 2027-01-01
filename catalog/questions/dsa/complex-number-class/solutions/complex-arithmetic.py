class ComplexNumber:
    def __init__(self, real: int, imag: int):
        self.real = real
        self.imag = imag

    def plus(self, real: int, imag: int) -> None:
        self.real += real
        self.imag += imag

    def multiply(self, real: int, imag: int) -> None:
        # The four products all read the old parts. Each name says old part first, then given part.
        real_real = self.real * real
        real_imag = self.real * imag
        imag_real = self.imag * real
        imag_imag = self.imag * imag
        # i times i is -1, so the product of the two imaginary parts is taken away.
        new_real = real_real - imag_imag
        new_imag = real_imag + imag_real
        self.real = new_real
        self.imag = new_imag

    def print(self) -> str:
        return f'{self.real} + i{self.imag}'
