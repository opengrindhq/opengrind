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
        int copyReal = real < 0 ? -this.real : this.real;
        int copyImag = real < 0 ? -this.imag : this.imag;
        // The same number times i: the parts trade places, and the old imaginary part changes sign.
        int turnReal = imag < 0 ? this.imag : -this.imag;
        int turnImag = imag < 0 ? -this.real : this.real;
        int sumReal = 0, sumImag = 0;
        int added = 0, turned = 0;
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

    public String print() {
        return real + " + i" + imag;
    }
}
