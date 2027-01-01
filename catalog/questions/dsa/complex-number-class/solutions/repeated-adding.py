class ComplexNumber:
    def __init__(self, real: int, imag: int):
        self.real = real
        self.imag = imag

    def plus(self, real: int, imag: int) -> None:
        self.real += real
        self.imag += imag

    def multiply(self, real: int, imag: int) -> None:
        copy_real, copy_imag = self.real, self.imag
        # The same number times i: the parts trade places, and the old imaginary part changes sign.
        turn_real, turn_imag = -self.imag, self.real
        # A negative part adds opposite copies.
        if real < 0:
            copy_real, copy_imag = -copy_real, -copy_imag
        if imag < 0:
            turn_real, turn_imag = -turn_real, -turn_imag
        sum_real = sum_imag = 0
        added = turned = 0
        while added < abs(real):
            sum_real += copy_real
            sum_imag += copy_imag
            added += 1
        while turned < abs(imag):
            sum_real += turn_real
            sum_imag += turn_imag
            turned += 1
        self.real = sum_real
        self.imag = sum_imag

    def print(self) -> str:
        return f'{self.real} + i{self.imag}'
