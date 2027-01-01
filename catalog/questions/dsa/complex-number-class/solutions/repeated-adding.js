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
        const copyReal = real < 0 ? -this.real : this.real;
        const copyImag = real < 0 ? -this.imag : this.imag;
        // The same number times i: the parts trade places, and the old imaginary part changes sign.
        const turnReal = imag < 0 ? this.imag : -this.imag;
        const turnImag = imag < 0 ? -this.real : this.real;
        let sumReal = 0, sumImag = 0;
        let added = 0, turned = 0;
        while (added < Math.abs(real)) {
            sumReal += copyReal;
            sumImag += copyImag;
            added++;
        }
        while (turned < Math.abs(imag)) {
            sumReal += turnReal;
            sumImag += turnImag;
            turned++;
        }
        this.real = sumReal;
        this.imag = sumImag;
    }

    print() {
        return `${this.real} + i${this.imag}`;
    }
}
