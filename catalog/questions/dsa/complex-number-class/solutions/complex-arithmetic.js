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
        // The four products all read the old parts. Each name says old part first, then given part.
        const realReal = this.real * real;
        const realImag = this.real * imag;
        const imagReal = this.imag * real;
        const imagImag = this.imag * imag;
        // i times i is -1, so the product of the two imaginary parts is taken away.
        const newReal = realReal - imagImag;
        const newImag = realImag + imagReal;
        this.real = newReal;
        this.imag = newImag;
    }

    print() {
        return `${this.real} + i${this.imag}`;
    }
}
