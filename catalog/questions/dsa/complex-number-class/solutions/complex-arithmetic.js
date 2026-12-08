class ComplexNumber {
    constructor(real, imag) {
        this.real = real;
        this.imag = imag;
    }

    plus(real, imag) {
        this.real += real;
        this.imag += imag;
    }

    multiply(real, imag) {
        const newReal = this.real * real - this.imag * imag;
        const newImag = this.real * imag + this.imag * real;
        this.real = newReal;
        this.imag = newImag;
    }

    print() {
        return `${this.real} + i${this.imag}`;
    }
}
