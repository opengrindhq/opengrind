class ComplexNumber:
    def __init__(self, real: int, imag: int):
        self.real = real
        self.imag = imag

    def plus(self, real: int, imag: int) -> None:
        self.real += real
        self.imag += imag

    def multiply(self, real: int, imag: int) -> None:
        sum_real = 0
        sum_imag = 0
        # Add one copy of this number for each 1 in the given real part.
        copy_real, copy_imag = self.real, self.imag
        if real < 0:
            copy_real, copy_imag = -copy_real, -copy_imag
        for added in range(1, abs(real) + 1):
            sum_real += copy_real
            sum_imag += copy_imag
        # Add one copy times i for each 1 in the given imaginary part.
        turn_real, turn_imag = -self.imag, self.real
        if imag < 0:
            turn_real, turn_imag = -turn_real, -turn_imag
        for turned in range(1, abs(imag) + 1):
            sum_real += turn_real
            sum_imag += turn_imag
        self.real = sum_real
        self.imag = sum_imag

    def print(self) -> str:
        return f'{self.real} + i{self.imag}'
