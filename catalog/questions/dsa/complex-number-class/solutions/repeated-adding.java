class ComplexNumber {
    private int real;
    private int imag;

    public ComplexNumber(int real, int imag) {
        this.real = real;
        this.imag = imag;
    }

    public void plus(int real, int imag) {
        this.real += real;
        this.imag += imag;
    }

    public void multiply(int real, int imag) {
        int sumReal = 0;
        int sumImag = 0;
        // Add one copy of this number for each 1 in the given real part.
        int copyReal = real < 0 ? -this.real : this.real;
        int copyImag = real < 0 ? -this.imag : this.imag;
        for (int added = 1; added <= Math.abs(real); added++) {
            sumReal += copyReal;
            sumImag += copyImag;
        }
        // Add one copy times i for each 1 in the given imaginary part.
        int turnReal = imag < 0 ? this.imag : -this.imag;
        int turnImag = imag < 0 ? -this.real : this.real;
        for (int turned = 1; turned <= Math.abs(imag); turned++) {
            sumReal += turnReal;
            sumImag += turnImag;
        }
        this.real = sumReal;
        this.imag = sumImag;
    }

    public String print() {
        return real + " + i" + imag;
    }
}
