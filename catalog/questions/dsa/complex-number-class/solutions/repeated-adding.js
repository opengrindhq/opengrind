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
        let sumReal = 0;
        let sumImag = 0;
        // Add one copy of this number for each 1 in the given real part.
        const copyReal = real < 0 ? -this.real : this.real;
        const copyImag = real < 0 ? -this.imag : this.imag;
        for (let added = 1; added <= Math.abs(real); added++) {
            sumReal += copyReal;
            sumImag += copyImag;
        }
        // Add one copy times i for each 1 in the given imaginary part.
        const turnReal = imag < 0 ? this.imag : -this.imag;
        const turnImag = imag < 0 ? -this.real : this.real;
        for (let turned = 1; turned <= Math.abs(imag); turned++) {
            sumReal += turnReal;
            sumImag += turnImag;
        }
        this.real = sumReal;
        this.imag = sumImag;
    }

    print() {
        return `${this.real} + i${this.imag}`;
    }
}
