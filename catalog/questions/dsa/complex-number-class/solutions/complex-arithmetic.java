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
        int newReal = this.real * real - this.imag * imag;
        int newImag = this.real * imag + this.imag * real;
        this.real = newReal;
        this.imag = newImag;
    }

    public String print() {
        return real + " + i" + imag;
    }
}
